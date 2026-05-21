namespace MaamTin;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel rootLayoutPanel = null!;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Button logoutButton = null!;
    private TabControl mainTabControl = null!;
    private TabPage dashboardTabPage = null!;
    private TabPage userManagementTabPage = null!;
    private TabPage attendanceTabPage = null!;
    private TabPage inventoryTabPage = null!;
    private TabPage payrollTabPage = null!;
    private TabPage reportsTabPage = null!;
    private TableLayoutPanel dashboardLayoutPanel = null!;
    private GroupBox employeesGroupBox = null!;
    private Label employeesValueLabel = null!;
    private GroupBox activeAccountsGroupBox = null!;
    private Label activeAccountsValueLabel = null!;
    private GroupBox attendanceTodayGroupBox = null!;
    private Label attendanceTodayValueLabel = null!;
    private GroupBox inventoryCountsGroupBox = null!;
    private Label inventoryCountsValueLabel = null!;
    private GroupBox payrollThisMonthGroupBox = null!;
    private Label payrollValueLabel = null!;
    private GroupBox dashboardNotesGroupBox = null!;
    private Label dashboardNotesLabel = null!;
    private Button dashboardEditProfileButton = null!;
    private Button dashboardLogoutButton = null!;
    private TableLayoutPanel userManagementLayoutPanel = null!;
    private FlowLayoutPanel userActionsPanel = null!;
    private TextBox userSearchTextBox = null!;
    private Button searchUsersButton = null!;
    private Button addUserButton = null!;
    private Button editUserButton = null!;
    private Button createAccountButton = null!;
    private Button toggleStatusButton = null!;
    private Button resetPasswordButton = null!;
    private DataGridView usersGrid = null!;
    private TableLayoutPanel attendanceLayoutPanel = null!;
    private FlowLayoutPanel attendanceFormPanel = null!;
    private Panel attendanceEmployeePanel = null!;
    private Label attendanceEmployeeLabel = null!;
    private ComboBox attendanceEmployeeComboBox = null!;
    private Panel attendanceDatePanel = null!;
    private Label attendanceDateLabel = null!;
    private DateTimePicker attendanceDatePicker = null!;
    private Panel attendanceStatusPanel = null!;
    private Label attendanceStatusLabel = null!;
    private ComboBox attendanceStatusComboBox = null!;
    private Panel attendanceRemarksPanel = null!;
    private Label attendanceRemarksLabel = null!;
    private TextBox attendanceRemarksTextBox = null!;
    private Button saveAttendanceButton = null!;
    private Button deleteAttendanceButton = null!;
    private DataGridView attendanceGrid = null!;
    private TableLayoutPanel inventoryLayoutPanel = null!;
    private FlowLayoutPanel inventoryFormPanel = null!;
    private Panel inventoryItemPanel = null!;
    private Label inventoryItemLabel = null!;
    private ComboBox inventoryItemComboBox = null!;
    private Panel inventoryDatePanel = null!;
    private Label inventoryDateLabel = null!;
    private DateTimePicker inventoryDatePicker = null!;
    private Panel recordedStockPanel = null!;
    private Label recordedStockLabel = null!;
    private Label recordedStockValueLabel = null!;
    private Panel actualCountPanel = null!;
    private Label actualCountLabel = null!;
    private NumericUpDown inventoryActualCountNumeric = null!;
    private Panel variancePanel = null!;
    private Label varianceLabel = null!;
    private Label varianceValueLabel = null!;
    private Panel inventoryRemarksPanel = null!;
    private Label inventoryRemarksLabel = null!;
    private TextBox inventoryRemarksTextBox = null!;
    private Button saveInventoryCountButton = null!;
    private Button deleteInventoryCountButton = null!;
    private DataGridView inventoryGrid = null!;
    private TableLayoutPanel payrollLayoutPanel = null!;
    private FlowLayoutPanel payrollFormPanel = null!;
    private Panel payrollEmployeePanel = null!;
    private Label payrollEmployeeLabel = null!;
    private ComboBox payrollEmployeeComboBox = null!;
    private Panel payrollStartPanel = null!;
    private Label payrollStartLabel = null!;
    private DateTimePicker payrollStartPicker = null!;
    private Panel payrollEndPanel = null!;
    private Label payrollEndLabel = null!;
    private DateTimePicker payrollEndPicker = null!;
    private Panel basicPayPanel = null!;
    private Label basicPayLabel = null!;
    private NumericUpDown basicPayNumeric = null!;
    private Panel allowancePanel = null!;
    private Label allowanceLabel = null!;
    private NumericUpDown allowanceNumeric = null!;
    private Panel deductionPanel = null!;
    private Label deductionLabel = null!;
    private NumericUpDown deductionNumeric = null!;
    private Panel payrollRemarksPanel = null!;
    private Label payrollRemarksLabel = null!;
    private TextBox payrollRemarksTextBox = null!;
    private Panel netPayPanel = null!;
    private Label netPayLabel = null!;
    private Label netPayValueLabel = null!;
    private Button processPayrollButton = null!;
    private Button deletePayrollButton = null!;
    private DataGridView payrollGrid = null!;
    private TableLayoutPanel reportsLayoutPanel = null!;
    private FlowLayoutPanel reportsFormPanel = null!;
    private Panel reportTypePanel = null!;
    private Label reportTypeLabel = null!;
    private ComboBox reportTypeComboBox = null!;
    private Panel reportFromPanel = null!;
    private Label reportFromLabel = null!;
    private DateTimePicker reportFromPicker = null!;
    private Panel reportToPanel = null!;
    private Label reportToLabel = null!;
    private DateTimePicker reportToPicker = null!;
    private Panel reportSignerPanel = null!;
    private Label reportSignerLabel = null!;
    private TextBox reportSignerTextBox = null!;
    private Button previewReportButton = null!;
    private Button exportExcelTemplateButton = null!;
    private Label exportNoteLabel = null!;
    private DataGridView reportGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayoutPanel = new TableLayoutPanel();
        headerPanel = new Panel();
        logoutButton = new Button();
        subtitleLabel = new Label();
        titleLabel = new Label();
        mainTabControl = new TabControl();
        dashboardTabPage = new TabPage();
        dashboardLayoutPanel = new TableLayoutPanel();
        dashboardNotesGroupBox = new GroupBox();
        dashboardNotesLabel = new Label();
        dashboardEditProfileButton = new Button();
        dashboardLogoutButton = new Button();
        payrollThisMonthGroupBox = new GroupBox();
        payrollValueLabel = CreateMetricLabel();
        inventoryCountsGroupBox = new GroupBox();
        inventoryCountsValueLabel = CreateMetricLabel();
        attendanceTodayGroupBox = new GroupBox();
        attendanceTodayValueLabel = CreateMetricLabel();
        activeAccountsGroupBox = new GroupBox();
        activeAccountsValueLabel = CreateMetricLabel();
        employeesGroupBox = new GroupBox();
        employeesValueLabel = CreateMetricLabel();
        userManagementTabPage = new TabPage();
        userManagementLayoutPanel = new TableLayoutPanel();
        usersGrid = new DataGridView();
        userActionsPanel = new FlowLayoutPanel();
        userSearchTextBox = new TextBox();
        searchUsersButton = new Button();
        addUserButton = new Button();
        editUserButton = new Button();
        createAccountButton = new Button();
        toggleStatusButton = new Button();
        resetPasswordButton = new Button();
        attendanceTabPage = new TabPage();
        attendanceLayoutPanel = new TableLayoutPanel();
        attendanceGrid = new DataGridView();
        attendanceFormPanel = new FlowLayoutPanel();
        attendanceEmployeePanel = CreateFieldPanel("Employee", out attendanceEmployeeLabel);
        attendanceEmployeeComboBox = new ComboBox();
        attendanceDatePanel = CreateFieldPanel("Date", out attendanceDateLabel);
        attendanceDatePicker = new DateTimePicker();
        attendanceStatusPanel = CreateFieldPanel("Status", out attendanceStatusLabel);
        attendanceStatusComboBox = new ComboBox();
        attendanceRemarksPanel = CreateFieldPanel("Remarks", out attendanceRemarksLabel);
        attendanceRemarksTextBox = new TextBox();
        saveAttendanceButton = new Button();
        deleteAttendanceButton = new Button();
        inventoryTabPage = new TabPage();
        inventoryLayoutPanel = new TableLayoutPanel();
        inventoryGrid = new DataGridView();
        inventoryFormPanel = new FlowLayoutPanel();
        inventoryItemPanel = CreateFieldPanel("Office Supply Item", out inventoryItemLabel);
        inventoryItemComboBox = new ComboBox();
        inventoryDatePanel = CreateFieldPanel("Count Date", out inventoryDateLabel);
        inventoryDatePicker = new DateTimePicker();
        recordedStockPanel = CreateFieldPanel("Recorded Stock", out recordedStockLabel);
        recordedStockValueLabel = new Label();
        actualCountPanel = CreateFieldPanel("Actual Count", out actualCountLabel);
        inventoryActualCountNumeric = new NumericUpDown();
        variancePanel = CreateFieldPanel("Variance", out varianceLabel);
        varianceValueLabel = new Label();
        inventoryRemarksPanel = CreateFieldPanel("Remarks", out inventoryRemarksLabel);
        inventoryRemarksTextBox = new TextBox();
        saveInventoryCountButton = new Button();
        deleteInventoryCountButton = new Button();
        payrollTabPage = new TabPage();
        payrollLayoutPanel = new TableLayoutPanel();
        payrollGrid = new DataGridView();
        payrollFormPanel = new FlowLayoutPanel();
        payrollEmployeePanel = CreateFieldPanel("Employee", out payrollEmployeeLabel);
        payrollEmployeeComboBox = new ComboBox();
        payrollStartPanel = CreateFieldPanel("Period Start", out payrollStartLabel);
        payrollStartPicker = new DateTimePicker();
        payrollEndPanel = CreateFieldPanel("Period End", out payrollEndLabel);
        payrollEndPicker = new DateTimePicker();
        basicPayPanel = CreateFieldPanel("Basic Pay", out basicPayLabel);
        basicPayNumeric = new NumericUpDown();
        allowancePanel = CreateFieldPanel("Allowance", out allowanceLabel);
        allowanceNumeric = new NumericUpDown();
        deductionPanel = CreateFieldPanel("Deduction", out deductionLabel);
        deductionNumeric = new NumericUpDown();
        payrollRemarksPanel = CreateFieldPanel("Remarks", out payrollRemarksLabel);
        payrollRemarksTextBox = new TextBox();
        netPayPanel = CreateFieldPanel("Net Pay", out netPayLabel);
        netPayValueLabel = new Label();
        processPayrollButton = new Button();
        deletePayrollButton = new Button();
        reportsTabPage = new TabPage();
        reportsLayoutPanel = new TableLayoutPanel();
        reportGrid = new DataGridView();
        reportsFormPanel = new FlowLayoutPanel();
        reportTypePanel = CreateFieldPanel("Report Type", out reportTypeLabel);
        reportTypeComboBox = new ComboBox();
        reportFromPanel = CreateFieldPanel("From", out reportFromLabel);
        reportFromPicker = new DateTimePicker();
        reportToPanel = CreateFieldPanel("To", out reportToLabel);
        reportToPicker = new DateTimePicker();
        reportSignerPanel = CreateFieldPanel("Signatory", out reportSignerLabel);
        reportSignerTextBox = new TextBox();
        previewReportButton = new Button();
        exportExcelTemplateButton = new Button();
        exportNoteLabel = new Label();
        rootLayoutPanel.SuspendLayout();
        headerPanel.SuspendLayout();
        mainTabControl.SuspendLayout();
        dashboardTabPage.SuspendLayout();
        dashboardLayoutPanel.SuspendLayout();
        dashboardNotesGroupBox.SuspendLayout();
        payrollThisMonthGroupBox.SuspendLayout();
        inventoryCountsGroupBox.SuspendLayout();
        attendanceTodayGroupBox.SuspendLayout();
        activeAccountsGroupBox.SuspendLayout();
        employeesGroupBox.SuspendLayout();
        userManagementTabPage.SuspendLayout();
        userManagementLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)usersGrid).BeginInit();
        userActionsPanel.SuspendLayout();
        attendanceTabPage.SuspendLayout();
        attendanceLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)attendanceGrid).BeginInit();
        attendanceFormPanel.SuspendLayout();
        inventoryTabPage.SuspendLayout();
        inventoryLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)inventoryGrid).BeginInit();
        inventoryFormPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)inventoryActualCountNumeric).BeginInit();
        payrollTabPage.SuspendLayout();
        payrollLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)payrollGrid).BeginInit();
        payrollFormPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)basicPayNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)allowanceNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deductionNumeric).BeginInit();
        reportsTabPage.SuspendLayout();
        reportsLayoutPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)reportGrid).BeginInit();
        reportsFormPanel.SuspendLayout();
        SuspendLayout();
        rootLayoutPanel.ColumnCount = 1;
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayoutPanel.Controls.Add(headerPanel, 0, 0);
        rootLayoutPanel.Controls.Add(mainTabControl, 0, 1);
        rootLayoutPanel.Dock = DockStyle.Fill;
        rootLayoutPanel.RowCount = 2;
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayoutPanel.Location = new Point(0, 0);
        rootLayoutPanel.Name = "rootLayoutPanel";
        rootLayoutPanel.Size = new Size(1200, 760);
        headerPanel.BackColor = Color.FromArgb(24, 62, 108);
        headerPanel.Controls.Add(logoutButton);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(20, 14, 20, 14);
        logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logoutButton.BackColor = Color.FromArgb(220, 38, 38);
        logoutButton.Cursor = Cursors.Hand;
        logoutButton.FlatAppearance.BorderSize = 0;
        logoutButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
        logoutButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68);
        logoutButton.FlatStyle = FlatStyle.Flat;
        logoutButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        logoutButton.ForeColor = Color.White;
        logoutButton.Location = new Point(1048, 18);
        logoutButton.Name = "logoutButton";
        logoutButton.Size = new Size(128, 40);
        logoutButton.TabIndex = 0;
        logoutButton.Text = "Log Out";
        logoutButton.UseVisualStyleBackColor = false;
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.WhiteSmoke;
        subtitleLabel.Location = new Point(22, 54);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(47, 15);
        subtitleLabel.Text = "subtitle";
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(22, 14);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(280, 37);
        titleLabel.Text = "LeVogue Information System";
        mainTabControl.Controls.Add(dashboardTabPage);
        mainTabControl.Controls.Add(userManagementTabPage);
        mainTabControl.Controls.Add(attendanceTabPage);
        mainTabControl.Controls.Add(inventoryTabPage);
        mainTabControl.Controls.Add(payrollTabPage);
        mainTabControl.Controls.Add(reportsTabPage);
        mainTabControl.Dock = DockStyle.Fill;
        mainTabControl.Font = new Font("Segoe UI", 10F);
        mainTabControl.Location = new Point(3, 95);
        mainTabControl.Name = "mainTabControl";
        mainTabControl.SelectedIndex = 0;
        mainTabControl.Size = new Size(1194, 662);
        ConfigureDashboard();
        ConfigureUserManagement();
        ConfigureAttendance();
        ConfigureInventory();
        ConfigurePayroll();
        ConfigureReports();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1200, 760);
        Controls.Add(rootLayoutPanel);
        MinimumSize = new Size(1200, 760);
        Name = "MainForm";
        WindowState = FormWindowState.Maximized;
        rootLayoutPanel.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        mainTabControl.ResumeLayout(false);
        dashboardTabPage.ResumeLayout(false);
        dashboardLayoutPanel.ResumeLayout(false);
        dashboardNotesGroupBox.ResumeLayout(false);
        payrollThisMonthGroupBox.ResumeLayout(false);
        inventoryCountsGroupBox.ResumeLayout(false);
        attendanceTodayGroupBox.ResumeLayout(false);
        activeAccountsGroupBox.ResumeLayout(false);
        employeesGroupBox.ResumeLayout(false);
        userManagementTabPage.ResumeLayout(false);
        userManagementLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)usersGrid).EndInit();
        userActionsPanel.ResumeLayout(false);
        userActionsPanel.PerformLayout();
        attendanceTabPage.ResumeLayout(false);
        attendanceLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)attendanceGrid).EndInit();
        attendanceFormPanel.ResumeLayout(false);
        inventoryTabPage.ResumeLayout(false);
        inventoryLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)inventoryGrid).EndInit();
        inventoryFormPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)inventoryActualCountNumeric).EndInit();
        payrollTabPage.ResumeLayout(false);
        payrollLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)payrollGrid).EndInit();
        payrollFormPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)basicPayNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)allowanceNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)deductionNumeric).EndInit();
        reportsTabPage.ResumeLayout(false);
        reportsLayoutPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)reportGrid).EndInit();
        reportsFormPanel.ResumeLayout(false);
        reportsFormPanel.PerformLayout();
        ResumeLayout(false);
    }

    private void ConfigureDashboard()
    {
        dashboardTabPage.Controls.Add(dashboardLayoutPanel);
        dashboardTabPage.Text = "Dashboard";
        dashboardLayoutPanel.ColumnCount = 3;
        dashboardLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        dashboardLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        dashboardLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        dashboardLayoutPanel.Controls.Add(employeesGroupBox, 0, 0);
        dashboardLayoutPanel.Controls.Add(activeAccountsGroupBox, 1, 0);
        dashboardLayoutPanel.Controls.Add(attendanceTodayGroupBox, 2, 0);
        dashboardLayoutPanel.Controls.Add(inventoryCountsGroupBox, 0, 1);
        dashboardLayoutPanel.Controls.Add(payrollThisMonthGroupBox, 1, 1);
        dashboardLayoutPanel.Controls.Add(dashboardNotesGroupBox, 2, 1);
        dashboardLayoutPanel.Dock = DockStyle.Fill;
        dashboardLayoutPanel.Padding = new Padding(18);
        dashboardLayoutPanel.RowCount = 2;
        dashboardLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        dashboardLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        ConfigureMetricGroup(employeesGroupBox, "Employees", Color.FromArgb(219, 234, 254), employeesValueLabel);
        ConfigureMetricGroup(activeAccountsGroupBox, "Active Accounts", Color.FromArgb(220, 252, 231), activeAccountsValueLabel);
        ConfigureMetricGroup(attendanceTodayGroupBox, "Attendance Today", Color.FromArgb(254, 240, 138), attendanceTodayValueLabel);
        ConfigureMetricGroup(inventoryCountsGroupBox, "Inventory Counts", Color.FromArgb(255, 228, 230), inventoryCountsValueLabel);
        ConfigureMetricGroup(payrollThisMonthGroupBox, "Payroll This Month", Color.FromArgb(243, 232, 255), payrollValueLabel);
        dashboardNotesGroupBox.Controls.Add(dashboardNotesLabel);
        dashboardNotesGroupBox.Controls.Add(dashboardEditProfileButton);
        dashboardNotesGroupBox.Controls.Add(dashboardLogoutButton);
        dashboardNotesGroupBox.Dock = DockStyle.Fill;
        dashboardNotesGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dashboardNotesGroupBox.Text = "Session";
        dashboardNotesLabel.Dock = DockStyle.Top;
        dashboardNotesLabel.Height = 16;
        dashboardNotesLabel.Padding = new Padding(12);
        dashboardNotesLabel.Text = string.Empty;
        dashboardEditProfileButton.Anchor = AnchorStyles.None;
        dashboardEditProfileButton.BackColor = Color.FromArgb(24, 62, 108);
        dashboardEditProfileButton.Cursor = Cursors.Hand;
        dashboardEditProfileButton.FlatAppearance.BorderSize = 0;
        dashboardEditProfileButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 48, 88);
        dashboardEditProfileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        dashboardEditProfileButton.FlatStyle = FlatStyle.Flat;
        dashboardEditProfileButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        dashboardEditProfileButton.ForeColor = Color.White;
        dashboardEditProfileButton.Location = new Point(48, 54);
        dashboardEditProfileButton.Name = "dashboardEditProfileButton";
        dashboardEditProfileButton.Size = new Size(190, 46);
        dashboardEditProfileButton.TabIndex = 1;
        dashboardEditProfileButton.Text = "Edit Profile";
        dashboardEditProfileButton.UseVisualStyleBackColor = false;
        dashboardLogoutButton.Anchor = AnchorStyles.None;
        dashboardLogoutButton.BackColor = Color.FromArgb(220, 38, 38);
        dashboardLogoutButton.Cursor = Cursors.Hand;
        dashboardLogoutButton.FlatAppearance.BorderSize = 0;
        dashboardLogoutButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
        dashboardLogoutButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68);
        dashboardLogoutButton.FlatStyle = FlatStyle.Flat;
        dashboardLogoutButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        dashboardLogoutButton.ForeColor = Color.White;
        dashboardLogoutButton.Location = new Point(48, 112);
        dashboardLogoutButton.Name = "dashboardLogoutButton";
        dashboardLogoutButton.Size = new Size(190, 46);
        dashboardLogoutButton.TabIndex = 2;
        dashboardLogoutButton.Text = "Log Out";
        dashboardLogoutButton.UseVisualStyleBackColor = false;
    }

    private void ConfigureUserManagement()
    {
        userManagementTabPage.Controls.Add(userManagementLayoutPanel);
        userManagementTabPage.Text = "User Management";
        userManagementLayoutPanel.ColumnCount = 1;
        userManagementLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        userManagementLayoutPanel.Controls.Add(userActionsPanel, 0, 0);
        userManagementLayoutPanel.Controls.Add(usersGrid, 0, 1);
        userManagementLayoutPanel.Dock = DockStyle.Fill;
        userManagementLayoutPanel.Padding = new Padding(12);
        userManagementLayoutPanel.RowCount = 2;
        userManagementLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        userManagementLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        userActionsPanel.Controls.Add(userSearchTextBox);
        userActionsPanel.Controls.Add(searchUsersButton);
        userActionsPanel.Controls.Add(addUserButton);
        userActionsPanel.Controls.Add(editUserButton);
        userActionsPanel.Controls.Add(createAccountButton);
        userActionsPanel.Controls.Add(toggleStatusButton);
        userActionsPanel.Controls.Add(resetPasswordButton);
        userActionsPanel.Dock = DockStyle.Fill;
        userActionsPanel.Padding = new Padding(0, 8, 0, 0);
        userSearchTextBox.PlaceholderText = "Search user, employee, city...";
        userSearchTextBox.Size = new Size(230, 23);
        searchUsersButton.Text = "Search";
        searchUsersButton.Size = new Size(90, 30);
        addUserButton.Text = "Add Employee + Account";
        addUserButton.Size = new Size(180, 30);
        editUserButton.Text = "Edit / Create Account";
        editUserButton.Size = new Size(150, 30);
        createAccountButton.Text = "Create Account";
        createAccountButton.Size = new Size(120, 30);
        toggleStatusButton.Text = "Toggle Status";
        toggleStatusButton.Size = new Size(120, 30);
        resetPasswordButton.Text = "Reset Password";
        resetPasswordButton.Size = new Size(120, 30);
    }

    private void ConfigureAttendance()
    {
        attendanceTabPage.Controls.Add(attendanceLayoutPanel);
        attendanceTabPage.Text = "Attendance";
        ConfigureTransactionLayout(attendanceLayoutPanel, attendanceFormPanel, attendanceGrid);
        attendanceFormPanel.Controls.Add(attendanceEmployeePanel);
        attendanceFormPanel.Controls.Add(attendanceDatePanel);
        attendanceFormPanel.Controls.Add(attendanceStatusPanel);
        attendanceFormPanel.Controls.Add(attendanceRemarksPanel);
        attendanceFormPanel.Controls.Add(saveAttendanceButton);
        attendanceFormPanel.Controls.Add(deleteAttendanceButton);
        ConfigureCombo(attendanceEmployeeComboBox);
        ConfigureDatePicker(attendanceDatePicker);
        ConfigureCombo(attendanceStatusComboBox);
        ConfigureText(attendanceRemarksTextBox, 220);
        ConfigureButton(saveAttendanceButton, "Save Attendance", 130);
        ConfigureButton(deleteAttendanceButton, "Delete Selected", 120);
        AddControlToFieldPanel(attendanceEmployeePanel, attendanceEmployeeComboBox);
        AddControlToFieldPanel(attendanceDatePanel, attendanceDatePicker);
        AddControlToFieldPanel(attendanceStatusPanel, attendanceStatusComboBox);
        AddControlToFieldPanel(attendanceRemarksPanel, attendanceRemarksTextBox);
    }

    private void ConfigureInventory()
    {
        inventoryTabPage.Controls.Add(inventoryLayoutPanel);
        inventoryTabPage.Text = "Inventory Count";
        ConfigureTransactionLayout(inventoryLayoutPanel, inventoryFormPanel, inventoryGrid);
        inventoryFormPanel.Controls.Add(inventoryItemPanel);
        inventoryFormPanel.Controls.Add(inventoryDatePanel);
        inventoryFormPanel.Controls.Add(recordedStockPanel);
        inventoryFormPanel.Controls.Add(actualCountPanel);
        inventoryFormPanel.Controls.Add(variancePanel);
        inventoryFormPanel.Controls.Add(inventoryRemarksPanel);
        inventoryFormPanel.Controls.Add(saveInventoryCountButton);
        inventoryFormPanel.Controls.Add(deleteInventoryCountButton);
        ConfigureCombo(inventoryItemComboBox);
        ConfigureDatePicker(inventoryDatePicker);
        ConfigureValueLabel(recordedStockValueLabel);
        ConfigureNumeric(inventoryActualCountNumeric, 0, 999999, 2);
        ConfigureValueLabel(varianceValueLabel);
        ConfigureText(inventoryRemarksTextBox, 220);
        ConfigureButton(saveInventoryCountButton, "Save Count", 130);
        ConfigureButton(deleteInventoryCountButton, "Delete Selected", 120);
        AddControlToFieldPanel(inventoryItemPanel, inventoryItemComboBox);
        AddControlToFieldPanel(inventoryDatePanel, inventoryDatePicker);
        AddControlToFieldPanel(recordedStockPanel, recordedStockValueLabel);
        AddControlToFieldPanel(actualCountPanel, inventoryActualCountNumeric);
        AddControlToFieldPanel(variancePanel, varianceValueLabel);
        AddControlToFieldPanel(inventoryRemarksPanel, inventoryRemarksTextBox);
    }

    private void ConfigurePayroll()
    {
        payrollTabPage.Controls.Add(payrollLayoutPanel);
        payrollTabPage.Text = "Payroll";
        ConfigureTransactionLayout(payrollLayoutPanel, payrollFormPanel, payrollGrid);
        payrollFormPanel.Controls.Add(payrollEmployeePanel);
        payrollFormPanel.Controls.Add(payrollStartPanel);
        payrollFormPanel.Controls.Add(payrollEndPanel);
        payrollFormPanel.Controls.Add(basicPayPanel);
        payrollFormPanel.Controls.Add(allowancePanel);
        payrollFormPanel.Controls.Add(deductionPanel);
        payrollFormPanel.Controls.Add(payrollRemarksPanel);
        payrollFormPanel.Controls.Add(netPayPanel);
        payrollFormPanel.Controls.Add(processPayrollButton);
        payrollFormPanel.Controls.Add(deletePayrollButton);
        ConfigureCombo(payrollEmployeeComboBox);
        ConfigureDatePicker(payrollStartPicker);
        ConfigureDatePicker(payrollEndPicker);
        ConfigureNumeric(basicPayNumeric, 1, 9999999, 2);
        basicPayNumeric.Value = 1000;
        ConfigureNumeric(allowanceNumeric, 0, 9999999, 2);
        ConfigureNumeric(deductionNumeric, 0, 9999999, 2);
        ConfigureText(payrollRemarksTextBox, 220);
        ConfigureValueLabel(netPayValueLabel);
        ConfigureButton(processPayrollButton, "Process Payroll", 130);
        ConfigureButton(deletePayrollButton, "Delete Selected", 120);
        AddControlToFieldPanel(payrollEmployeePanel, payrollEmployeeComboBox);
        AddControlToFieldPanel(payrollStartPanel, payrollStartPicker);
        AddControlToFieldPanel(payrollEndPanel, payrollEndPicker);
        AddControlToFieldPanel(basicPayPanel, basicPayNumeric);
        AddControlToFieldPanel(allowancePanel, allowanceNumeric);
        AddControlToFieldPanel(deductionPanel, deductionNumeric);
        AddControlToFieldPanel(payrollRemarksPanel, payrollRemarksTextBox);
        AddControlToFieldPanel(netPayPanel, netPayValueLabel);
    }

    private void ConfigureReports()
    {
        reportsTabPage.Controls.Add(reportsLayoutPanel);
        reportsTabPage.Text = "Reports";
        ConfigureTransactionLayout(reportsLayoutPanel, reportsFormPanel, reportGrid);
        reportsFormPanel.Controls.Add(reportTypePanel);
        reportsFormPanel.Controls.Add(reportFromPanel);
        reportsFormPanel.Controls.Add(reportToPanel);
        reportsFormPanel.Controls.Add(reportSignerPanel);
        reportsFormPanel.Controls.Add(previewReportButton);
        reportsFormPanel.Controls.Add(exportExcelTemplateButton);
        reportsFormPanel.Controls.Add(exportNoteLabel);
        ConfigureCombo(reportTypeComboBox);
        ConfigureDatePicker(reportFromPicker);
        ConfigureDatePicker(reportToPicker);
        ConfigureText(reportSignerTextBox, 230);
        ConfigureButton(previewReportButton, "Preview Report", 120);
        ConfigureButton(exportExcelTemplateButton, "Export Excel Template", 165);
        exportNoteLabel.AutoSize = true;
        exportNoteLabel.MaximumSize = new Size(520, 0);
        exportNoteLabel.Margin = new Padding(10, 30, 0, 0);
        exportNoteLabel.ForeColor = Color.FromArgb(24, 62, 108);
        exportNoteLabel.Text = "Exports the current report grid to an Excel Sheet.";
        AddControlToFieldPanel(reportTypePanel, reportTypeComboBox);
        AddControlToFieldPanel(reportFromPanel, reportFromPicker);
        AddControlToFieldPanel(reportToPanel, reportToPicker);
        AddControlToFieldPanel(reportSignerPanel, reportSignerTextBox);
    }

    private void ConfigureTransactionLayout(TableLayoutPanel layout, FlowLayoutPanel formPanel, DataGridView grid)
    {
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(formPanel, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(12);
        layout.RowCount = 2;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        formPanel.AutoScroll = true;
        formPanel.Dock = DockStyle.Fill;
        formPanel.WrapContents = true;
    }

    private void ConfigureMetricGroup(GroupBox groupBox, string title, Color backColor, Label valueLabel)
    {
        groupBox.BackColor = backColor;
        groupBox.Controls.Add(valueLabel);
        groupBox.Dock = DockStyle.Fill;
        groupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        groupBox.Padding = new Padding(14);
        groupBox.Text = title;
    }

    private static Label CreateMetricLabel()
    {
        return new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "0",
        };
    }

    private static Panel CreateFieldPanel(string labelText, out Label label)
    {
        var panel = new Panel
        {
            Width = 240,
            Height = 74,
            Margin = new Padding(6),
        };

        label = new Label
        {
            Dock = DockStyle.Top,
            Height = 22,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Text = labelText,
        };

        panel.Controls.Add(label);
        return panel;
    }

    private static void AddControlToFieldPanel(Panel panel, Control control)
    {
        control.Left = 0;
        control.Top = 28;
        panel.Controls.Add(control);
    }

    private static void ConfigureCombo(ComboBox comboBox)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.Width = 220;
    }

    private static void ConfigureDatePicker(DateTimePicker picker)
    {
        picker.Width = 180;
    }

    private static void ConfigureText(TextBox textBox, int width)
    {
        textBox.Width = width;
    }

    private static void ConfigureButton(Button button, string text, int width)
    {
        button.Text = text;
        button.Width = width;
        button.Height = 32;
    }

    private static void ConfigureValueLabel(Label label)
    {
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        label.Text = "0.00";
    }

    private static void ConfigureNumeric(NumericUpDown numeric, decimal minimum, decimal maximum, int decimals)
    {
        numeric.Width = 120;
        numeric.Minimum = minimum;
        numeric.Maximum = maximum;
        numeric.DecimalPlaces = decimals;
        numeric.ThousandsSeparator = true;
    }
}

