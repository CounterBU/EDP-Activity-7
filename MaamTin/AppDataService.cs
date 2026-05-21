using System.Data;
using System.Text.Json;

namespace MaamTin;

public sealed class AppDataService
{
    private readonly string _dataDirectory;
    private readonly string _dataFile;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public AppDataService()
    {
        _dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        _dataFile = Path.Combine(_dataDirectory, "app-data.json");
        Directory.CreateDirectory(_dataDirectory);
        Store = LoadOrCreateAndNormalize();
    }

    public AppDataStore Store { get; private set; }

    public UserAccount? Authenticate(string username, string password)
    {
        var user = Store.UserAccounts.FirstOrDefault(item =>
            string.Equals(item.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user is null || user.Status != AccountStatus.Active)
        {
            return null;
        }

        return SecurityHelper.Verify(password, user.PasswordHash) ? user : null;
    }

    public string? GetSecurityQuestion(string username)
    {
        var user = Store.UserAccounts.FirstOrDefault(item =>
            string.Equals(item.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        return user?.SecurityQuestion;
    }

    public void RecoverPassword(string username, string securityAnswer, string newPassword)
    {
        var user = Store.UserAccounts.FirstOrDefault(item =>
            string.Equals(item.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user is null)
        {
            throw new InvalidOperationException("The username was not found.");
        }

        if (string.IsNullOrWhiteSpace(securityAnswer) || !SecurityHelper.Verify(securityAnswer.Trim(), user.SecurityAnswerHash))
        {
            throw new InvalidOperationException("The security answer is incorrect.");
        }

        if (string.IsNullOrWhiteSpace(newPassword))
        {
            throw new InvalidOperationException("Please enter a new password.");
        }

        user.PasswordHash = SecurityHelper.Hash(newPassword.Trim());
        user.UpdatedAt = DateTime.Now;
        Save();
    }

    public DashboardSnapshot GetDashboardSnapshot()
    {
        return new DashboardSnapshot
        {
            EmployeeCount = Store.Employees.Count,
            ActiveAccountCount = Store.UserAccounts.Count(item => item.Status == AccountStatus.Active),
            AttendanceTodayCount = Store.AttendanceTransactions.Count(item => item.WorkDate.Date == DateTime.Today),
            InventoryCountCount = Store.InventoryCountTransactions.Count,
            PayrollThisMonthCount = Store.PayrollTransactions.Count(item => item.PeriodEnd.Month == DateTime.Today.Month && item.PeriodEnd.Year == DateTime.Today.Year),
        };
    }

    public List<UserGridRow> SearchUsers(string search)
    {
        var query = from employee in Store.Employees
                    join department in Store.Departments on employee.DepartmentId equals department.DepartmentId
                    join account in Store.UserAccounts on employee.EmpId equals account.EmpId into employeeAccounts
                    from user in employeeAccounts.DefaultIfEmpty()
                    select new UserGridRow
                    {
                        UserId = user?.UserId ?? 0,
                        EmpId = employee.EmpId,
                        EmployeeName = employee.FullName,
                        DepartmentName = department.DepartmentName,
                        Salary = employee.Salary,
                        City = employee.City,
                        Username = user?.Username ?? "No Account",
                        Email = user?.Email ?? "-",
                        Role = user?.Role.ToString() ?? "-",
                        Status = user?.Status.ToString() ?? "-",
                        AccountState = user is null ? "No Account" : "Has Account",
                    };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLowerInvariant();
            query = query.Where(item =>
                item.EmpId.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                item.EmployeeName.ToLowerInvariant().Contains(keyword) ||
                item.DepartmentName.ToLowerInvariant().Contains(keyword) ||
                item.Username.ToLowerInvariant().Contains(keyword) ||
                item.Email.ToLowerInvariant().Contains(keyword) ||
                item.Status.ToLowerInvariant().Contains(keyword) ||
                item.AccountState.ToLowerInvariant().Contains(keyword) ||
                item.City.ToLowerInvariant().Contains(keyword));
        }

        return query.OrderBy(item => item.EmployeeName).ToList();
    }

    public List<Department> GetDepartments() => Store.Departments.OrderBy(item => item.DepartmentName).ToList();

    public List<InventoryItem> GetInventoryItems() => Store.InventoryItems.OrderBy(item => item.ItemName).ToList();

    public List<Employee> GetEmployees() => Store.Employees.OrderBy(item => item.LastName).ThenBy(item => item.FirstName).ToList();

    public InventoryItem? GetInventoryItem(int itemId) => Store.InventoryItems.FirstOrDefault(item => item.ItemId == itemId);

    public UserEditorModel GetUserEditorModel(int userId)
    {
        var user = Store.UserAccounts.First(item => item.UserId == userId);
        var employee = Store.Employees.First(item => item.EmpId == user.EmpId);

        return new UserEditorModel
        {
            UserId = user.UserId,
            OriginalEmpId = employee.EmpId,
            EmpId = employee.EmpId,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            LastName = employee.LastName,
            DepartmentId = employee.DepartmentId,
            Salary = employee.Salary,
            City = employee.City,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status,
            SecurityQuestion = user.SecurityQuestion,
        };
    }

    public UserEditorModel GetEmployeeAccountCreationModel(int empId)
    {
        var employee = Store.Employees.First(item => item.EmpId == empId);
        var existingUser = Store.UserAccounts.FirstOrDefault(item => item.EmpId == empId);

        return new UserEditorModel
        {
            UserId = existingUser?.UserId,
            OriginalEmpId = employee.EmpId,
            EmpId = employee.EmpId,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            LastName = employee.LastName,
            DepartmentId = employee.DepartmentId,
            Salary = employee.Salary,
            City = employee.City,
            Username = existingUser?.Username ?? string.Empty,
            Email = existingUser?.Email ?? string.Empty,
            Role = existingUser?.Role ?? UserRole.Staff,
            Status = existingUser?.Status ?? AccountStatus.Active,
            SecurityQuestion = existingUser?.SecurityQuestion ?? "What is the default password?",
        };
    }

    public void SaveUser(UserEditorModel model)
    {
        ValidateUserModel(model);

        if (model.UserId is null && model.OriginalEmpId is null)
        {
            if (Store.Employees.Any(item => item.EmpId == model.EmpId))
            {
                throw new InvalidOperationException("Employee ID already exists.");
            }

            if (Store.UserAccounts.Any(item => string.Equals(item.Username, model.Username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            var employee = new Employee
            {
                EmpId = model.EmpId,
                FirstName = model.FirstName.Trim(),
                MiddleName = model.MiddleName.Trim(),
                LastName = model.LastName.Trim(),
                DepartmentId = model.DepartmentId,
                Salary = model.Salary,
                City = model.City.Trim(),
            };

            var user = new UserAccount
            {
                UserId = Store.NextUserId++,
                EmpId = model.EmpId,
                Username = model.Username.Trim(),
                PasswordHash = SecurityHelper.Hash(string.IsNullOrWhiteSpace(model.Password) ? "drowssap" : model.Password),
                Email = string.IsNullOrWhiteSpace(model.Email) ? $"{model.Username.Trim()}@maamtin.local" : model.Email.Trim(),
                Role = model.Role,
                Status = model.Status,
                SecurityQuestion = string.IsNullOrWhiteSpace(model.SecurityQuestion) ? "What is the default password?" : model.SecurityQuestion.Trim(),
                SecurityAnswerHash = SecurityHelper.Hash(string.IsNullOrWhiteSpace(model.SecurityAnswer) ? "drowssap" : model.SecurityAnswer),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            Store.Employees.Add(employee);
            Store.UserAccounts.Add(user);
            Store.NextEmployeeId = Math.Max(Store.NextEmployeeId, model.EmpId + 1);
        }
        else if (model.UserId is null && model.OriginalEmpId is not null)
        {
            var originalEmpId = model.OriginalEmpId ?? throw new InvalidOperationException("Original employee reference is required.");
            var employee = Store.Employees.First(item => item.EmpId == originalEmpId);

            if (Store.UserAccounts.Any(item => item.EmpId == employee.EmpId))
            {
                throw new InvalidOperationException("This employee already has an account.");
            }

            if (Store.UserAccounts.Any(item => string.Equals(item.Username, model.Username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            if (model.EmpId != employee.EmpId && Store.Employees.Any(item => item.EmpId == model.EmpId))
            {
                throw new InvalidOperationException("Employee ID already exists.");
            }

            employee.EmpId = model.EmpId;
            employee.FirstName = model.FirstName.Trim();
            employee.MiddleName = model.MiddleName.Trim();
            employee.LastName = model.LastName.Trim();
            employee.DepartmentId = model.DepartmentId;
            employee.Salary = model.Salary;
            employee.City = model.City.Trim();

            foreach (var attendance in Store.AttendanceTransactions.Where(item => item.EmpId == originalEmpId))
            {
                attendance.EmpId = model.EmpId;
            }

            foreach (var payroll in Store.PayrollTransactions.Where(item => item.EmpId == originalEmpId))
            {
                payroll.EmpId = model.EmpId;
            }

            var user = new UserAccount
            {
                UserId = Store.NextUserId++,
                EmpId = model.EmpId,
                Username = model.Username.Trim(),
                PasswordHash = SecurityHelper.Hash(string.IsNullOrWhiteSpace(model.Password) ? "drowssap" : model.Password),
                Email = string.IsNullOrWhiteSpace(model.Email) ? $"{model.Username.Trim()}@levogue.local" : model.Email.Trim(),
                Role = model.Role,
                Status = model.Status,
                SecurityQuestion = string.IsNullOrWhiteSpace(model.SecurityQuestion) ? "What is the default password?" : model.SecurityQuestion.Trim(),
                SecurityAnswerHash = SecurityHelper.Hash(string.IsNullOrWhiteSpace(model.SecurityAnswer) ? "drowssap" : model.SecurityAnswer),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            Store.UserAccounts.Add(user);
            Store.NextEmployeeId = Math.Max(Store.NextEmployeeId, model.EmpId + 1);
        }
        else
        {
            var userId = model.UserId ?? throw new InvalidOperationException("User account reference is required.");
            var user = Store.UserAccounts.First(item => item.UserId == userId);
            var employee = Store.Employees.First(item => item.EmpId == user.EmpId);

            if (Store.UserAccounts.Any(item =>
                    item.UserId != user.UserId &&
                    string.Equals(item.Username, model.Username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            if (model.EmpId != employee.EmpId && Store.Employees.Any(item => item.EmpId == model.EmpId))
            {
                throw new InvalidOperationException("Employee ID already exists.");
            }

            employee.EmpId = model.EmpId;
            employee.FirstName = model.FirstName.Trim();
            employee.MiddleName = model.MiddleName.Trim();
            employee.LastName = model.LastName.Trim();
            employee.DepartmentId = model.DepartmentId;
            employee.Salary = model.Salary;
            employee.City = model.City.Trim();

            user.EmpId = model.EmpId;
            user.Username = model.Username.Trim();
            user.Email = string.IsNullOrWhiteSpace(model.Email) ? $"{model.Username.Trim()}@maamtin.local" : model.Email.Trim();
            user.Role = model.Role;
            user.Status = model.Status;
            user.SecurityQuestion = string.IsNullOrWhiteSpace(model.SecurityQuestion) ? user.SecurityQuestion : model.SecurityQuestion.Trim();
            user.UpdatedAt = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.PasswordHash = SecurityHelper.Hash(model.Password);
            }

            if (!string.IsNullOrWhiteSpace(model.SecurityAnswer))
            {
                user.SecurityAnswerHash = SecurityHelper.Hash(model.SecurityAnswer);
            }

            foreach (var attendance in Store.AttendanceTransactions.Where(item => item.EmpId == model.OriginalEmpId))
            {
                attendance.EmpId = model.EmpId;
            }

            foreach (var payroll in Store.PayrollTransactions.Where(item => item.EmpId == model.OriginalEmpId))
            {
                payroll.EmpId = model.EmpId;
            }
        }

        Save();
    }

    public void ToggleUserStatus(int userId)
    {
        var user = Store.UserAccounts.First(item => item.UserId == userId);
        user.Status = user.Status == AccountStatus.Active ? AccountStatus.Inactive : AccountStatus.Active;
        user.UpdatedAt = DateTime.Now;
        Save();
    }

    public void ResetPassword(int userId, string password = "drowssap")
    {
        var user = Store.UserAccounts.First(item => item.UserId == userId);
        user.PasswordHash = SecurityHelper.Hash(password);
        user.UpdatedAt = DateTime.Now;
        Save();
    }

    public void AddAttendance(int empId, DateTime workDate, string status, string remarks, int encodedByUserId)
    {
        if (Store.AttendanceTransactions.Any(item => item.EmpId == empId && item.WorkDate.Date == workDate.Date))
        {
            throw new InvalidOperationException("Attendance for this employee and date already exists.");
        }

        Store.AttendanceTransactions.Add(new AttendanceTransaction
        {
            AttendanceId = Store.NextAttendanceId++,
            EmpId = empId,
            WorkDate = workDate.Date,
            Status = status.Trim(),
            Remarks = remarks.Trim(),
            EncodedByUserId = encodedByUserId,
            CreatedAt = DateTime.Now,
        });

        Save();
    }

    public void DeleteAttendance(int attendanceId)
    {
        Store.AttendanceTransactions.RemoveAll(item => item.AttendanceId == attendanceId);
        Save();
    }

    public void AddInventoryCount(int itemId, DateTime countDate, decimal actualCount, string remarks, int countedByUserId)
    {
        var item = Store.InventoryItems.FirstOrDefault(entry => entry.ItemId == itemId)
            ?? throw new InvalidOperationException("Please select an inventory item.");

        if (actualCount < 0)
        {
            throw new InvalidOperationException("Actual count cannot be negative.");
        }

        var recordedStock = item.CurrentStock;
        var variance = actualCount - recordedStock;

        Store.InventoryCountTransactions.Add(new InventoryCountTransaction
        {
            InventoryCountId = Store.NextInventoryCountId++,
            ItemId = itemId,
            CountDate = countDate.Date,
            RecordedStock = recordedStock,
            ActualCount = actualCount,
            Variance = variance,
            Remarks = remarks.Trim(),
            CountedByUserId = countedByUserId,
            CreatedAt = DateTime.Now,
        });

        item.CurrentStock = actualCount;
        Save();
    }

    public void DeleteInventoryCount(int inventoryCountId)
    {
        Store.InventoryCountTransactions.RemoveAll(item => item.InventoryCountId == inventoryCountId);
        Save();
    }

    public decimal ComputeNetPay(decimal basicPay, decimal allowance, decimal deduction)
    {
        return basicPay + allowance - deduction;
    }

    public void AddPayroll(int empId, DateTime startDate, DateTime endDate, decimal basicPay, decimal allowance, decimal deduction, string remarks, int processedByUserId)
    {
        if (endDate.Date < startDate.Date)
        {
            throw new InvalidOperationException("End date cannot be earlier than start date.");
        }

        if (basicPay <= 0)
        {
            throw new InvalidOperationException("Basic pay must be greater than zero.");
        }

        Store.PayrollTransactions.Add(new PayrollTransaction
        {
            PayrollId = Store.NextPayrollId++,
            EmpId = empId,
            PeriodStart = startDate.Date,
            PeriodEnd = endDate.Date,
            BasicPay = basicPay,
            Allowance = allowance,
            Deduction = deduction,
            NetPay = ComputeNetPay(basicPay, allowance, deduction),
            Remarks = remarks.Trim(),
            ProcessedByUserId = processedByUserId,
            CreatedAt = DateTime.Now,
        });

        Save();
    }

    public void DeletePayroll(int payrollId)
    {
        Store.PayrollTransactions.RemoveAll(item => item.PayrollId == payrollId);
        Save();
    }

    public List<object> GetAttendanceGrid(UserAccount currentUser)
    {
        var query = from attendance in Store.AttendanceTransactions
                    join employee in Store.Employees on attendance.EmpId equals employee.EmpId
                    join user in Store.UserAccounts on attendance.EncodedByUserId equals user.UserId
                    where currentUser.Role == UserRole.Administrator || attendance.EmpId == currentUser.EmpId
                    orderby attendance.WorkDate descending, employee.LastName
                    select new
                    {
                        attendance.AttendanceId,
                        attendance.EmpId,
                        Employee = employee.FullName,
                        attendance.WorkDate,
                        attendance.Status,
                        attendance.Remarks,
                        EncodedBy = user.Username,
                    };

        return query.Cast<object>().ToList();
    }

    public List<object> GetInventoryGrid(UserAccount currentUser)
    {
        var query = from inventory in Store.InventoryCountTransactions
                    join item in Store.InventoryItems on inventory.ItemId equals item.ItemId
                    join user in Store.UserAccounts on inventory.CountedByUserId equals user.UserId
                    where currentUser.Role == UserRole.Administrator || inventory.CountedByUserId == currentUser.UserId
                    orderby inventory.CountDate descending, item.ItemName
                    select new
                    {
                        inventory.InventoryCountId,
                        inventory.ItemId,
                        item.ItemName,
                        item.Category,
                        item.Location,
                        inventory.CountDate,
                        inventory.RecordedStock,
                        inventory.ActualCount,
                        inventory.Variance,
                        item.Unit,
                        inventory.Remarks,
                        CountedBy = user.Username,
                    };

        return query.Cast<object>().ToList();
    }

    public List<object> GetPayrollGrid(UserAccount currentUser)
    {
        var query = from payroll in Store.PayrollTransactions
                    join employee in Store.Employees on payroll.EmpId equals employee.EmpId
                    join user in Store.UserAccounts on payroll.ProcessedByUserId equals user.UserId
                    where currentUser.Role == UserRole.Administrator || payroll.EmpId == currentUser.EmpId
                    orderby payroll.PeriodEnd descending, employee.LastName
                    select new
                    {
                        payroll.PayrollId,
                        payroll.EmpId,
                        Employee = employee.FullName,
                        payroll.PeriodStart,
                        payroll.PeriodEnd,
                        payroll.BasicPay,
                        payroll.Allowance,
                        payroll.Deduction,
                        payroll.NetPay,
                        payroll.Remarks,
                        ProcessedBy = user.Username,
                    };

        return query.Cast<object>().ToList();
    }

    public DataTable BuildReportTable(ReportType reportType, DateTime fromDate, DateTime toDate, UserAccount currentUser)
    {
        return reportType switch
        {
            ReportType.AttendanceSummary => BuildAttendanceReport(fromDate, toDate, currentUser),
            ReportType.InventoryCounts => BuildInventoryReport(fromDate, toDate, currentUser),
            ReportType.PayrollSummary => BuildPayrollReport(fromDate, toDate, currentUser),
            _ => throw new InvalidOperationException("Unsupported report type."),
        };
    }

    public string GetEmployeeDisplayName(int empId)
    {
        return Store.Employees.FirstOrDefault(item => item.EmpId == empId)?.FullName ?? $"Employee {empId}";
    }

    public string GetDepartmentName(int departmentId)
    {
        return Store.Departments.FirstOrDefault(item => item.DepartmentId == departmentId)?.DepartmentName ?? "Unknown";
    }

    public string GetUserDisplayName(int userId)
    {
        var user = Store.UserAccounts.FirstOrDefault(item => item.UserId == userId);
        if (user is null)
        {
            return "Unknown";
        }

        return $"{GetEmployeeDisplayName(user.EmpId)} ({user.Username})";
    }

    private void ValidateUserModel(UserEditorModel model)
    {
        if (model.EmpId <= 0)
        {
            throw new InvalidOperationException("Employee ID is required.");
        }

        if (string.IsNullOrWhiteSpace(model.FirstName) ||
            string.IsNullOrWhiteSpace(model.MiddleName) ||
            string.IsNullOrWhiteSpace(model.LastName) ||
            string.IsNullOrWhiteSpace(model.City) ||
            string.IsNullOrWhiteSpace(model.Username))
        {
            throw new InvalidOperationException("All employee and username fields are required.");
        }

        if (model.DepartmentId <= 0)
        {
            throw new InvalidOperationException("Please select a department.");
        }

        if (model.Salary <= 0)
        {
            throw new InvalidOperationException("Salary must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(model.Email) && string.IsNullOrWhiteSpace(model.Username))
        {
            throw new InvalidOperationException("Username is required for account creation.");
        }
    }

    private DataTable BuildAttendanceReport(DateTime fromDate, DateTime toDate, UserAccount currentUser)
    {
        var table = new DataTable("Attendance Summary");
        table.Columns.Add("Attendance ID", typeof(int));
        table.Columns.Add("Employee ID", typeof(int));
        table.Columns.Add("Employee", typeof(string));
        table.Columns.Add("Department", typeof(string));
        table.Columns.Add("Work Date", typeof(DateTime));
        table.Columns.Add("Status", typeof(string));
        table.Columns.Add("Remarks", typeof(string));

        var query = from attendance in Store.AttendanceTransactions
                    join employee in Store.Employees on attendance.EmpId equals employee.EmpId
                    where currentUser.Role == UserRole.Administrator || attendance.EmpId == currentUser.EmpId
                    where attendance.WorkDate.Date >= fromDate.Date && attendance.WorkDate.Date <= toDate.Date
                    orderby attendance.WorkDate descending, employee.LastName
                    select new
                    {
                        attendance.AttendanceId,
                        attendance.EmpId,
                        Employee = employee.FullName,
                        Department = GetDepartmentName(employee.DepartmentId),
                        attendance.WorkDate,
                        attendance.Status,
                        attendance.Remarks,
                    };

        foreach (var item in query)
        {
            table.Rows.Add(item.AttendanceId, item.EmpId, item.Employee, item.Department, item.WorkDate, item.Status, item.Remarks);
        }

        return table;
    }

    private DataTable BuildInventoryReport(DateTime fromDate, DateTime toDate, UserAccount currentUser)
    {
        var table = new DataTable("Inventory Count Summary");
        table.Columns.Add("Inventory Count ID", typeof(int));
        table.Columns.Add("Item ID", typeof(int));
        table.Columns.Add("Item", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Location", typeof(string));
        table.Columns.Add("Count Date", typeof(DateTime));
        table.Columns.Add("Recorded Stock", typeof(decimal));
        table.Columns.Add("Actual Count", typeof(decimal));
        table.Columns.Add("Variance", typeof(decimal));
        table.Columns.Add("Unit", typeof(string));
        table.Columns.Add("Remarks", typeof(string));

        var query = from inventory in Store.InventoryCountTransactions
                    join item in Store.InventoryItems on inventory.ItemId equals item.ItemId
                    where currentUser.Role == UserRole.Administrator || inventory.CountedByUserId == currentUser.UserId
                    where inventory.CountDate.Date >= fromDate.Date && inventory.CountDate.Date <= toDate.Date
                    orderby inventory.CountDate descending, item.ItemName
                    select new
                    {
                        inventory.InventoryCountId,
                        inventory.ItemId,
                        item.ItemName,
                        item.Category,
                        item.Location,
                        inventory.CountDate,
                        inventory.RecordedStock,
                        inventory.ActualCount,
                        inventory.Variance,
                        item.Unit,
                        inventory.Remarks,
                    };

        foreach (var item in query)
        {
            table.Rows.Add(item.InventoryCountId, item.ItemId, item.ItemName, item.Category, item.Location, item.CountDate, item.RecordedStock, item.ActualCount, item.Variance, item.Unit, item.Remarks);
        }

        return table;
    }

    private DataTable BuildPayrollReport(DateTime fromDate, DateTime toDate, UserAccount currentUser)
    {
        var table = new DataTable("Payroll Summary");
        table.Columns.Add("Payroll ID", typeof(int));
        table.Columns.Add("Employee ID", typeof(int));
        table.Columns.Add("Employee", typeof(string));
        table.Columns.Add("Period Start", typeof(DateTime));
        table.Columns.Add("Period End", typeof(DateTime));
        table.Columns.Add("Basic Pay", typeof(decimal));
        table.Columns.Add("Allowance", typeof(decimal));
        table.Columns.Add("Deduction", typeof(decimal));
        table.Columns.Add("Net Pay", typeof(decimal));
        table.Columns.Add("Remarks", typeof(string));

        var query = from payroll in Store.PayrollTransactions
                    join employee in Store.Employees on payroll.EmpId equals employee.EmpId
                    where currentUser.Role == UserRole.Administrator || payroll.EmpId == currentUser.EmpId
                    where payroll.PeriodEnd.Date >= fromDate.Date && payroll.PeriodEnd.Date <= toDate.Date
                    orderby payroll.PeriodEnd descending, employee.LastName
                    select new
                    {
                        payroll.PayrollId,
                        payroll.EmpId,
                        Employee = employee.FullName,
                        payroll.PeriodStart,
                        payroll.PeriodEnd,
                        payroll.BasicPay,
                        payroll.Allowance,
                        payroll.Deduction,
                        payroll.NetPay,
                        payroll.Remarks,
                    };

        foreach (var item in query)
        {
            table.Rows.Add(item.PayrollId, item.EmpId, item.Employee, item.PeriodStart, item.PeriodEnd, item.BasicPay, item.Allowance, item.Deduction, item.NetPay, item.Remarks);
        }

        return table;
    }

    private AppDataStore LoadOrCreateAndNormalize()
    {
        AppDataStore store;

        if (File.Exists(_dataFile))
        {
            var json = File.ReadAllText(_dataFile);
            store = JsonSerializer.Deserialize<AppDataStore>(json, _jsonOptions) ?? CreateSeedData();
        }
        else
        {
            store = CreateSeedData();
        }

        if (NormalizeStore(store))
        {
            File.WriteAllText(_dataFile, JsonSerializer.Serialize(store, _jsonOptions));
        }

        return store;
    }

    private void Save()
    {
        File.WriteAllText(_dataFile, JsonSerializer.Serialize(Store, _jsonOptions));
    }

    private static bool NormalizeStore(AppDataStore store)
    {
        var changed = false;

        store.Departments ??= [];
        store.Employees ??= [];
        store.UserAccounts ??= [];
        store.AttendanceTransactions ??= [];
        store.InventoryItems ??= [];
        store.InventoryCountTransactions ??= [];
        store.PayrollTransactions ??= [];

        if (store.InventoryItems.Count == 0)
        {
            store.InventoryItems.AddRange(
            [
                new InventoryItem { ItemId = 6001, ItemName = "Bond Paper A4", Category = "Stationery", Unit = "Ream", ReorderLevel = 10, CurrentStock = 28, Location = "Supply Cabinet A" },
                new InventoryItem { ItemId = 6002, ItemName = "Blue Ballpen", Category = "Stationery", Unit = "Box", ReorderLevel = 8, CurrentStock = 15, Location = "Supply Cabinet A" },
                new InventoryItem { ItemId = 6003, ItemName = "Printer Toner 85A", Category = "IT Supplies", Unit = "Cartridge", ReorderLevel = 3, CurrentStock = 6, Location = "IT Stock Room" },
                new InventoryItem { ItemId = 6004, ItemName = "Alcohol 500ml", Category = "Cleaning", Unit = "Bottle", ReorderLevel = 6, CurrentStock = 20, Location = "Pantry Shelf" },
                new InventoryItem { ItemId = 6005, ItemName = "Staple Wire Small", Category = "Stationery", Unit = "Box", ReorderLevel = 5, CurrentStock = 18, Location = "Supply Cabinet B" },
            ]);
            changed = true;
        }

        if (store.InventoryCountTransactions.Count == 0)
        {
            store.InventoryCountTransactions.AddRange(
            [
                new InventoryCountTransaction { InventoryCountId = 7001, ItemId = 6001, CountDate = DateTime.Today.AddDays(-6), RecordedStock = 30, ActualCount = 28, Variance = -2, Remarks = "Issued to accounting team", CountedByUserId = 1, CreatedAt = DateTime.Now },
                new InventoryCountTransaction { InventoryCountId = 7002, ItemId = 6003, CountDate = DateTime.Today.AddDays(-4), RecordedStock = 5, ActualCount = 6, Variance = 1, Remarks = "One cartridge delivered and stocked", CountedByUserId = 1, CreatedAt = DateTime.Now },
                new InventoryCountTransaction { InventoryCountId = 7003, ItemId = 6004, CountDate = DateTime.Today.AddDays(-2), RecordedStock = 22, ActualCount = 20, Variance = -2, Remarks = "Pantry release for office sanitation", CountedByUserId = 2, CreatedAt = DateTime.Now },
            ]);
            changed = true;
        }

        store.NextEmployeeId = Math.Max(store.NextEmployeeId, (store.Employees.Count == 0 ? 1008 : store.Employees.Max(item => item.EmpId) + 1));
        store.NextUserId = Math.Max(store.NextUserId, (store.UserAccounts.Count == 0 ? 3 : store.UserAccounts.Max(item => item.UserId) + 1));
        store.NextAttendanceId = Math.Max(store.NextAttendanceId, (store.AttendanceTransactions.Count == 0 ? 3001 : store.AttendanceTransactions.Max(item => item.AttendanceId) + 1));
        store.NextInventoryItemId = Math.Max(store.NextInventoryItemId, (store.InventoryItems.Count == 0 ? 6001 : store.InventoryItems.Max(item => item.ItemId) + 1));
        store.NextInventoryCountId = Math.Max(store.NextInventoryCountId, (store.InventoryCountTransactions.Count == 0 ? 7001 : store.InventoryCountTransactions.Max(item => item.InventoryCountId) + 1));
        store.NextPayrollId = Math.Max(store.NextPayrollId, (store.PayrollTransactions.Count == 0 ? 5001 : store.PayrollTransactions.Max(item => item.PayrollId) + 1));

        return changed;
    }

    private static AppDataStore CreateSeedData()
    {
        var store = new AppDataStore();

        store.Departments.AddRange(
        [
            new Department { DepartmentId = 101, DepartmentName = "Administration", ManagerName = "Francis Castuera" },
            new Department { DepartmentId = 102, DepartmentName = "Operations", ManagerName = "Liza Mendoza" },
            new Department { DepartmentId = 103, DepartmentName = "Information Technology", ManagerName = "Mark Reyes" },
        ]);

        store.Employees.AddRange(
        [
            new Employee { EmpId = 1001, FirstName = "Francis", MiddleName = "A.", LastName = "Castuera", DepartmentId = 101, Salary = 45000, City = "San Fernando" },
            new Employee { EmpId = 1002, FirstName = "Hide", MiddleName = "M.", LastName = "Flores", DepartmentId = 102, Salary = 22000, City = "Angeles" },
            new Employee { EmpId = 1003, FirstName = "Marco", MiddleName = "T.", LastName = "Santos", DepartmentId = 103, Salary = 38000, City = "Mabalacat" },
            new Employee { EmpId = 1004, FirstName = "Moe", MiddleName = "R.", LastName = "Lester", DepartmentId = 102, Salary = 24000, City = "San Fernando" },
            new Employee { EmpId = 1005, FirstName = "Jack", MiddleName = "P.", LastName = "Mehoff", DepartmentId = 101, Salary = 26000, City = "Angeles" },
            new Employee { EmpId = 1006, FirstName = "Lee", MiddleName = "J.", LastName = "Kibum", DepartmentId = 103, Salary = 41000, City = "Mabalacat" },
            new Employee { EmpId = 1007, FirstName = "Ray", MiddleName = "C.", LastName = "Feast", DepartmentId = 102, Salary = 23500, City = "Mexico" },
        ]);

        store.UserAccounts.AddRange(
        [
            new UserAccount
            {
                UserId = 1,
                EmpId = 1001,
                Username = "admin",
                PasswordHash = SecurityHelper.Hash("admin"),
                Email = "admin@maamtin.local",
                Role = UserRole.Administrator,
                Status = AccountStatus.Active,
                SecurityQuestion = "What is the default password?",
                SecurityAnswerHash = SecurityHelper.Hash("admin"),
                CreatedAt = DateTime.Today,
                UpdatedAt = DateTime.Today,
            },
            new UserAccount
            {
                UserId = 2,
                EmpId = 1002,
                Username = "employee",
                PasswordHash = SecurityHelper.Hash("employee"),
                Email = "employee@maamtin.local",
                Role = UserRole.Staff,
                Status = AccountStatus.Active,
                SecurityQuestion = "What is the default password?",
                SecurityAnswerHash = SecurityHelper.Hash("employee"),
                CreatedAt = DateTime.Today,
                UpdatedAt = DateTime.Today,
            },
        ]);

        store.InventoryItems.AddRange(
        [
            new InventoryItem { ItemId = 6001, ItemName = "Bond Paper A4", Category = "Stationery", Unit = "Ream", ReorderLevel = 10, CurrentStock = 28, Location = "Supply Cabinet A" },
            new InventoryItem { ItemId = 6002, ItemName = "Blue Ballpen", Category = "Stationery", Unit = "Box", ReorderLevel = 8, CurrentStock = 15, Location = "Supply Cabinet A" },
            new InventoryItem { ItemId = 6003, ItemName = "Printer Toner 85A", Category = "IT Supplies", Unit = "Cartridge", ReorderLevel = 3, CurrentStock = 6, Location = "IT Stock Room" },
            new InventoryItem { ItemId = 6004, ItemName = "Alcohol 500ml", Category = "Cleaning", Unit = "Bottle", ReorderLevel = 6, CurrentStock = 20, Location = "Pantry Shelf" },
            new InventoryItem { ItemId = 6005, ItemName = "Staple Wire Small", Category = "Stationery", Unit = "Box", ReorderLevel = 5, CurrentStock = 18, Location = "Supply Cabinet B" },
        ]);

        store.AttendanceTransactions.AddRange(
        [
            new AttendanceTransaction { AttendanceId = 3001, EmpId = 1001, WorkDate = DateTime.Today, Status = "Present", Remarks = "On time", EncodedByUserId = 1, CreatedAt = DateTime.Now },
            new AttendanceTransaction { AttendanceId = 3002, EmpId = 1002, WorkDate = DateTime.Today, Status = "Present", Remarks = "Field work", EncodedByUserId = 1, CreatedAt = DateTime.Now },
            new AttendanceTransaction { AttendanceId = 3003, EmpId = 1003, WorkDate = DateTime.Today, Status = "Late", Remarks = "10 minutes late", EncodedByUserId = 1, CreatedAt = DateTime.Now },
            new AttendanceTransaction { AttendanceId = 3004, EmpId = 1007, WorkDate = DateTime.Today, Status = "Absent", Remarks = "Sick leave", EncodedByUserId = 1, CreatedAt = DateTime.Now },
        ]);

        store.InventoryCountTransactions.AddRange(
        [
            new InventoryCountTransaction { InventoryCountId = 7001, ItemId = 6001, CountDate = DateTime.Today.AddDays(-6), RecordedStock = 30, ActualCount = 28, Variance = -2, Remarks = "Issued to accounting team", CountedByUserId = 1, CreatedAt = DateTime.Now },
            new InventoryCountTransaction { InventoryCountId = 7002, ItemId = 6003, CountDate = DateTime.Today.AddDays(-4), RecordedStock = 5, ActualCount = 6, Variance = 1, Remarks = "One cartridge delivered and stocked", CountedByUserId = 1, CreatedAt = DateTime.Now },
            new InventoryCountTransaction { InventoryCountId = 7003, ItemId = 6004, CountDate = DateTime.Today.AddDays(-2), RecordedStock = 22, ActualCount = 20, Variance = -2, Remarks = "Pantry release for office sanitation", CountedByUserId = 2, CreatedAt = DateTime.Now },
        ]);

        store.PayrollTransactions.AddRange(
        [
            new PayrollTransaction { PayrollId = 5001, EmpId = 1001, PeriodStart = DateTime.Today.AddDays(-14), PeriodEnd = DateTime.Today, BasicPay = 22500, Allowance = 1500, Deduction = 800, NetPay = 23200, Remarks = "Bi-weekly payroll", ProcessedByUserId = 1, CreatedAt = DateTime.Now },
            new PayrollTransaction { PayrollId = 5002, EmpId = 1002, PeriodStart = DateTime.Today.AddDays(-14), PeriodEnd = DateTime.Today, BasicPay = 11000, Allowance = 800, Deduction = 250, NetPay = 11550, Remarks = "Bi-weekly payroll", ProcessedByUserId = 1, CreatedAt = DateTime.Now },
            new PayrollTransaction { PayrollId = 5003, EmpId = 1003, PeriodStart = DateTime.Today.AddDays(-14), PeriodEnd = DateTime.Today, BasicPay = 19000, Allowance = 1200, Deduction = 450, NetPay = 19750, Remarks = "Bi-weekly payroll", ProcessedByUserId = 1, CreatedAt = DateTime.Now },
        ]);

        store.NextAttendanceId = 3005;
        store.NextInventoryItemId = 6006;
        store.NextInventoryCountId = 7004;
        store.NextPayrollId = 5004;

        return store;
    }
}

internal static class SecurityHelper
{
    public static string Hash(string value)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(value);
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }

    public static bool Verify(string rawValue, string hash)
    {
        return string.Equals(Hash(rawValue), hash, StringComparison.OrdinalIgnoreCase);
    }
}

