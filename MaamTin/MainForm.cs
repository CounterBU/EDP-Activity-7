using System.Data;

namespace MaamTin;

public sealed partial class MainForm : Form
{
    private readonly AppDataService _dataService;
    private readonly UserAccount _currentUser;
    private DataTable? _currentReportTable;
    private bool IsAdministrator => _currentUser.Role == UserRole.Administrator;

    public bool RequestLogout { get; private set; }

    public MainForm()
        : this(CreateDesignTimeDataService(), CreateDesignTimeUser())
    {
    }

    public MainForm(AppDataService dataService, UserAccount currentUser)
    {
        _dataService = dataService;
        _currentUser = currentUser;

        InitializeComponent();
        ConfigureControls();
        WireEvents();

        if (!IsAdministrator)
        {
            mainTabControl.TabPages.Remove(userManagementTabPage);
        }

        PopulateReferenceCombos();
        RefreshAllGrids();
        RefreshDashboard();
        UpdateNetPayPreview();
    }

    private void ConfigureControls()
    {
        Text = "LeVogue Information System";
        subtitleLabel.Text = $"Signed in as {_dataService.GetUserDisplayName(_currentUser.UserId)} | Role: {_currentUser.Role}";
        reportSignerTextBox.Text = _dataService.GetUserDisplayName(_currentUser.UserId);
        reportFromPicker.Value = DateTime.Today.AddDays(-30);
        reportToPicker.Value = DateTime.Today;

        attendanceStatusComboBox.DataSource = new[] { "Present", "Late", "Absent", "On Leave" };
        reportTypeComboBox.DataSource = Enum.GetValues<ReportType>();
        reportTypeComboBox.Format += (_, e) =>
        {
            if (e.ListItem is ReportType reportType)
            {
                e.Value = reportType switch
                {
                    ReportType.AttendanceSummary => "Attendance Summary",
                    ReportType.InventoryCounts => "Inventory Count Summary",
                    ReportType.PayrollSummary => "Payroll Summary",
                    _ => reportType.ToString(),
                };
            }
        };

        ConfigureGrid(usersGrid);
        ConfigureGrid(attendanceGrid);
        ConfigureGrid(inventoryGrid);
        ConfigureGrid(payrollGrid);
        ConfigureGrid(reportGrid);
    }

    private void WireEvents()
    {
        logoutButton.Click += (_, _) => LogoutAndReturnToLogin();
        dashboardLogoutButton.Click += (_, _) => LogoutAndReturnToLogin();
        dashboardEditProfileButton.Click += (_, _) => EditOwnProfile();
        searchUsersButton.Click += (_, _) => RefreshUserGrid();
        addUserButton.Click += (_, _) => AddUser();
        editUserButton.Click += (_, _) => EditUser();
        createAccountButton.Click += (_, _) => CreateAccountForSelectedEmployee();
        toggleStatusButton.Click += (_, _) => ToggleSelectedUser();
        resetPasswordButton.Click += (_, _) => ResetSelectedPassword();

        saveAttendanceButton.Click += (_, _) => SaveAttendance();
        deleteAttendanceButton.Click += (_, _) => DeleteSelectedAttendance();

        inventoryItemComboBox.SelectedIndexChanged += (_, _) => SyncInventorySelection();
        inventoryActualCountNumeric.ValueChanged += (_, _) => UpdateInventoryVariancePreview();
        saveInventoryCountButton.Click += (_, _) => SaveInventoryCount();
        deleteInventoryCountButton.Click += (_, _) => DeleteSelectedInventoryCount();

        basicPayNumeric.ValueChanged += (_, _) => UpdateNetPayPreview();
        allowanceNumeric.ValueChanged += (_, _) => UpdateNetPayPreview();
        deductionNumeric.ValueChanged += (_, _) => UpdateNetPayPreview();
        processPayrollButton.Click += (_, _) => SavePayroll();
        deletePayrollButton.Click += (_, _) => DeleteSelectedPayroll();

        previewReportButton.Click += (_, _) => LoadReport();
        exportExcelTemplateButton.Click += (_, _) => ExportCurrentReport();
    }

    private void PopulateReferenceCombos()
    {
        var employees = _dataService.GetEmployees()
            .Where(item => IsAdministrator || item.EmpId == _currentUser.EmpId)
            .Select(item => new { item.EmpId, Display = $"{item.EmpId} - {item.FullName}" })
            .ToList();

        BindCombo(attendanceEmployeeComboBox, employees, "Display", "EmpId");
        BindCombo(payrollEmployeeComboBox, employees, "Display", "EmpId");

        var inventoryItems = _dataService.GetInventoryItems()
            .Select(item => new { item.ItemId, Display = $"{item.ItemId} - {item.ItemName} ({item.Location})" })
            .ToList();

        BindCombo(inventoryItemComboBox, inventoryItems, "Display", "ItemId");
        attendanceEmployeeComboBox.Enabled = IsAdministrator;
        payrollEmployeeComboBox.Enabled = IsAdministrator;
        SyncInventorySelection();
    }

    private static void BindCombo(ComboBox comboBox, object dataSource, string displayMember, string valueMember)
    {
        comboBox.DataSource = null;
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = valueMember;
        comboBox.DataSource = dataSource;
    }

    private void RefreshAllGrids()
    {
        RefreshUserGrid();
        RefreshAttendanceGrid();
        RefreshInventoryGrid();
        RefreshPayrollGrid();
    }

    private void RefreshDashboard()
    {
        var snapshot = _dataService.GetDashboardSnapshot();
        employeesValueLabel.Text = snapshot.EmployeeCount.ToString();
        activeAccountsValueLabel.Text = snapshot.ActiveAccountCount.ToString();
        attendanceTodayValueLabel.Text = snapshot.AttendanceTodayCount.ToString();
        inventoryCountsValueLabel.Text = snapshot.InventoryCountCount.ToString();
        payrollValueLabel.Text = snapshot.PayrollThisMonthCount.ToString();
    }

    private void RefreshUserGrid()
    {
        usersGrid.DataSource = _currentUser.Role == UserRole.Administrator
            ? _dataService.SearchUsers(userSearchTextBox.Text)
            : null;
    }

    private void RefreshAttendanceGrid() => attendanceGrid.DataSource = _dataService.GetAttendanceGrid(_currentUser);

    private void RefreshInventoryGrid() => inventoryGrid.DataSource = _dataService.GetInventoryGrid(_currentUser);

    private void RefreshPayrollGrid() => payrollGrid.DataSource = _dataService.GetPayrollGrid(_currentUser);

    private void AddUser()
    {
        using var dialog = new UserEditorForm(_dataService.GetDepartments());
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SavedModel is null)
        {
            return;
        }

        TryDataOperation(() => _dataService.SaveUser(dialog.SavedModel), "Employee and account saved successfully.");
    }

    private void EditUser()
    {
        var empId = GetSelectedIntValue(usersGrid, "EmpId");
        if (empId is null)
        {
            ShowSelectionMessage("Please select an employee to edit.");
            return;
        }

        var userId = GetSelectedIntValue(usersGrid, "UserId") ?? 0;
        var model = userId > 0
            ? _dataService.GetUserEditorModel(userId)
            : _dataService.GetEmployeeAccountCreationModel(empId.Value);

        using var dialog = new UserEditorForm(_dataService.GetDepartments(), model);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SavedModel is null)
        {
            return;
        }

        var successMessage = userId > 0
            ? "Employee and account updated successfully."
            : "Account created for the selected employee.";

        TryDataOperation(() => _dataService.SaveUser(dialog.SavedModel), successMessage);
    }

    private void CreateAccountForSelectedEmployee()
    {
        var empId = GetSelectedIntValue(usersGrid, "EmpId");
        if (empId is null)
        {
            ShowSelectionMessage("Please select an employee first.");
            return;
        }

        var userId = GetSelectedIntValue(usersGrid, "UserId") ?? 0;
        if (userId > 0)
        {
            MessageBox.Show(this, "The selected employee already has an account. Use Edit / Create Account to update it.", "Account Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new UserEditorForm(_dataService.GetDepartments(), _dataService.GetEmployeeAccountCreationModel(empId.Value));
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SavedModel is null)
        {
            return;
        }

        TryDataOperation(() => _dataService.SaveUser(dialog.SavedModel), "Account created for the selected employee.");
    }

    private void EditOwnProfile()
    {
        using var dialog = new UserEditorForm(
            _dataService.GetDepartments(),
            _dataService.GetUserEditorModel(_currentUser.UserId),
            isSelfServiceProfileEdit: true);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SavedModel is null)
        {
            return;
        }

        TryDataOperation(() => _dataService.SaveUser(dialog.SavedModel), "Your profile was updated successfully.");
        subtitleLabel.Text = $"Signed in as {_dataService.GetUserDisplayName(_currentUser.UserId)} | Role: {_currentUser.Role}";
        reportSignerTextBox.Text = _dataService.GetUserDisplayName(_currentUser.UserId);
    }

    private void ToggleSelectedUser()
    {
        var userId = GetSelectedIntValue(usersGrid, "UserId");
        if (userId is null || userId.Value <= 0)
        {
            ShowSelectionMessage("Please select an employee with an existing account.");
            return;
        }

        TryDataOperation(() => _dataService.ToggleUserStatus(userId.Value), "User status updated.");
    }

    private void ResetSelectedPassword()
    {
        var userId = GetSelectedIntValue(usersGrid, "UserId");
        if (userId is null || userId.Value <= 0)
        {
            ShowSelectionMessage("Please select an employee with an existing account.");
            return;
        }

        TryDataOperation(() => _dataService.ResetPassword(userId.Value), "Password reset to drowssap.");
    }

    private void SaveAttendance()
    {
        TryDataOperation(() =>
        {
            _dataService.AddAttendance(
                GetSelectedComboValue(attendanceEmployeeComboBox),
                attendanceDatePicker.Value,
                attendanceStatusComboBox.Text,
                attendanceRemarksTextBox.Text,
                _currentUser.UserId);
        }, "Attendance transaction saved.");
    }

    private void DeleteSelectedAttendance()
    {
        var attendanceId = GetSelectedIntValue(attendanceGrid, "AttendanceId");
        if (attendanceId is null)
        {
            ShowSelectionMessage("Please select an attendance record.");
            return;
        }

        TryDataOperation(() => _dataService.DeleteAttendance(attendanceId.Value), "Attendance transaction deleted.");
    }

    private void SaveInventoryCount()
    {
        TryDataOperation(() =>
        {
            _dataService.AddInventoryCount(
                GetSelectedComboValue(inventoryItemComboBox),
                inventoryDatePicker.Value,
                inventoryActualCountNumeric.Value,
                inventoryRemarksTextBox.Text,
                _currentUser.UserId);
        }, "Inventory count transaction saved.");
    }

    private void DeleteSelectedInventoryCount()
    {
        var inventoryCountId = GetSelectedIntValue(inventoryGrid, "InventoryCountId");
        if (inventoryCountId is null)
        {
            ShowSelectionMessage("Please select an inventory count record.");
            return;
        }

        TryDataOperation(() => _dataService.DeleteInventoryCount(inventoryCountId.Value), "Inventory count transaction deleted.");
    }

    private void SavePayroll()
    {
        TryDataOperation(() =>
        {
            _dataService.AddPayroll(
                GetSelectedComboValue(payrollEmployeeComboBox),
                payrollStartPicker.Value,
                payrollEndPicker.Value,
                basicPayNumeric.Value,
                allowanceNumeric.Value,
                deductionNumeric.Value,
                payrollRemarksTextBox.Text,
                _currentUser.UserId);
        }, "Payroll transaction saved.");
    }

    private void DeleteSelectedPayroll()
    {
        var payrollId = GetSelectedIntValue(payrollGrid, "PayrollId");
        if (payrollId is null)
        {
            ShowSelectionMessage("Please select a payroll record.");
            return;
        }

        TryDataOperation(() => _dataService.DeletePayroll(payrollId.Value), "Payroll transaction deleted.");
    }

    private void LoadReport()
    {
        if (reportToPicker.Value.Date < reportFromPicker.Value.Date)
        {
            MessageBox.Show(this, "The report end date cannot be earlier than the start date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentReportTable = _dataService.BuildReportTable((ReportType)reportTypeComboBox.SelectedItem!, reportFromPicker.Value, reportToPicker.Value, _currentUser);
        reportGrid.DataSource = _currentReportTable;
    }

    private void ExportCurrentReport()
    {
        if (_currentReportTable is null)
        {
            LoadReport();
        }

        if (_currentReportTable is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"{((ReportType)reportTypeComboBox.SelectedItem!).ToString()}-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx",
            Title = "Export Excel Report",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            ExcelExportService.ExportReport(
                (ReportType)reportTypeComboBox.SelectedItem!,
                _currentReportTable,
                string.IsNullOrWhiteSpace(reportSignerTextBox.Text) ? _dataService.GetUserDisplayName(_currentUser.UserId) : reportSignerTextBox.Text.Trim(),
                _dataService.GetUserDisplayName(_currentUser.UserId),
                dialog.FileName);

            MessageBox.Show(this, "Excel report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateNetPayPreview()
    {
        netPayValueLabel.Text = _dataService.ComputeNetPay(basicPayNumeric.Value, allowanceNumeric.Value, deductionNumeric.Value).ToString("#,##0.00");
    }

    private void SyncInventorySelection()
    {
        var selectedValue = inventoryItemComboBox.SelectedValue;
        if (selectedValue is null)
        {
            recordedStockValueLabel.Text = "0.00";
            varianceValueLabel.Text = "0.00";
            return;
        }

        var item = _dataService.GetInventoryItem(Convert.ToInt32(selectedValue));
        if (item is null)
        {
            recordedStockValueLabel.Text = "0.00";
            varianceValueLabel.Text = "0.00";
            return;
        }

        recordedStockValueLabel.Text = item.CurrentStock.ToString("#,##0.00");
        inventoryActualCountNumeric.Value = Math.Min(inventoryActualCountNumeric.Maximum, item.CurrentStock);
        UpdateInventoryVariancePreview();
    }

    private void UpdateInventoryVariancePreview()
    {
        var selectedValue = inventoryItemComboBox.SelectedValue;
        if (selectedValue is null)
        {
            varianceValueLabel.Text = "0.00";
            return;
        }

        var item = _dataService.GetInventoryItem(Convert.ToInt32(selectedValue));
        var recordedStock = item?.CurrentStock ?? 0;
        recordedStockValueLabel.Text = recordedStock.ToString("#,##0.00");
        varianceValueLabel.Text = (inventoryActualCountNumeric.Value - recordedStock).ToString("#,##0.00");
    }

    private void TryDataOperation(Action action, string successMessage)
    {
        try
        {
            action();
            PopulateReferenceCombos();
            RefreshAllGrids();
            RefreshDashboard();
            MessageBox.Show(this, successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static int GetSelectedComboValue(ComboBox comboBox) => Convert.ToInt32(comboBox.SelectedValue);

    private static int? GetSelectedIntValue(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow?.Cells[columnName].Value is null)
        {
            return null;
        }

        return Convert.ToInt32(grid.CurrentRow.Cells[columnName].Value);
    }

    private void ShowSelectionMessage(string message)
    {
        MessageBox.Show(this, message, "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LogoutAndReturnToLogin()
    {
        var result = MessageBox.Show(this, "Do you want to log out and return to the login screen?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            return;
        }

        RequestLogout = true;
        Close();
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.Dock = DockStyle.Fill;
    }

    private static AppDataService CreateDesignTimeDataService()
    {
        return new AppDataService();
    }

    private static UserAccount CreateDesignTimeUser()
    {
        var dataService = new AppDataService();
        return dataService.Store.UserAccounts.FirstOrDefault()
            ?? new UserAccount
            {
                UserId = 1,
                EmpId = 1001,
                Username = "admin",
                Role = UserRole.Administrator,
                Status = AccountStatus.Active,
            };
    }
}

