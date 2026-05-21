using System.Text.Json.Serialization;

namespace MaamTin;

public enum UserRole
{
    Administrator,
    Staff
}

public enum AccountStatus
{
    Active,
    Inactive
}

public enum ReportType
{
    AttendanceSummary,
    InventoryCounts,
    PayrollSummary
}

public sealed class AppDataStore
{
    public int NextEmployeeId { get; set; } = 1008;
    public int NextUserId { get; set; } = 3;
    public int NextInventoryItemId { get; set; } = 6006;
    public int NextAttendanceId { get; set; } = 3008;
    public int NextInventoryCountId { get; set; } = 7004;
    public int NextPayrollId { get; set; } = 5001;
    public List<Department> Departments { get; set; } = [];
    public List<Employee> Employees { get; set; } = [];
    public List<UserAccount> UserAccounts { get; set; } = [];
    public List<InventoryItem> InventoryItems { get; set; } = [];
    public List<AttendanceTransaction> AttendanceTransactions { get; set; } = [];
    public List<InventoryCountTransaction> InventoryCountTransactions { get; set; } = [];
    public List<PayrollTransaction> PayrollTransactions { get; set; } = [];
}

public sealed class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
}

public sealed class Employee
{
    public int EmpId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public decimal Salary { get; set; }
    public string City { get; set; } = string.Empty;

    [JsonIgnore]
    public string FullName => $"{LastName}, {FirstName} {MiddleName}".Replace("  ", " ").Trim();
}

public sealed class UserAccount
{
    public int UserId { get; set; }
    public int EmpId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public string SecurityQuestion { get; set; } = string.Empty;
    public string SecurityAnswerHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public sealed class InventoryItem
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int ReorderLevel { get; set; }
    public decimal CurrentStock { get; set; }
    public string Location { get; set; } = string.Empty;
}

public sealed class AttendanceTransaction
{
    public int AttendanceId { get; set; }
    public int EmpId { get; set; }
    public DateTime WorkDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Present";
    public string Remarks { get; set; } = string.Empty;
    public int EncodedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public sealed class InventoryCountTransaction
{
    public int InventoryCountId { get; set; }
    public int ItemId { get; set; }
    public DateTime CountDate { get; set; } = DateTime.Today;
    public decimal RecordedStock { get; set; }
    public decimal ActualCount { get; set; }
    public decimal Variance { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public int CountedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public sealed class PayrollTransaction
{
    public int PayrollId { get; set; }
    public int EmpId { get; set; }
    public DateTime PeriodStart { get; set; } = DateTime.Today.AddDays(-14);
    public DateTime PeriodEnd { get; set; } = DateTime.Today;
    public decimal BasicPay { get; set; }
    public decimal Allowance { get; set; }
    public decimal Deduction { get; set; }
    public decimal NetPay { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public int ProcessedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public sealed class UserEditorModel
{
    public int? UserId { get; set; }
    public int? OriginalEmpId { get; set; }
    public int EmpId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public decimal Salary { get; set; }
    public string City { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Staff;
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public string SecurityQuestion { get; set; } = "What is the default password?";
    public string SecurityAnswer { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class UserGridRow
{
    public int UserId { get; set; }
    public int EmpId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string City { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string AccountState { get; set; } = string.Empty;
}

public sealed class DashboardSnapshot
{
    public int EmployeeCount { get; set; }
    public int ActiveAccountCount { get; set; }
    public int AttendanceTodayCount { get; set; }
    public int InventoryCountCount { get; set; }
    public int PayrollThisMonthCount { get; set; }
}

