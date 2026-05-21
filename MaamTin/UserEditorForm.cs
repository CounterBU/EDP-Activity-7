namespace MaamTin;

public sealed partial class UserEditorForm : Form
{
    private readonly UserEditorModel _model;
    private readonly bool _isExistingAccount;
    private readonly bool _isCreateAccountForExistingEmployee;
    private readonly bool _isSelfServiceProfileEdit;

    public UserEditorForm()
        : this(
            [
                new Department { DepartmentId = 101, DepartmentName = "Administration" },
                new Department { DepartmentId = 102, DepartmentName = "Operations" }
            ],
            new UserEditorModel
            {
                EmpId = 1001,
                FirstName = "First Name",
                MiddleName = "A.",
                LastName = "Last Name",
                DepartmentId = 101,
                Salary = 25000,
                City = "Sample City",
                Username = "sample.user",
                Email = "sample@levogue.local"
            })
    {
    }

    public UserEditorForm(IEnumerable<Department> departments, UserEditorModel? existingModel = null, bool isSelfServiceProfileEdit = false)
    {
        _model = existingModel ?? new UserEditorModel();
        _isExistingAccount = existingModel?.UserId is not null;
        _isCreateAccountForExistingEmployee = existingModel is not null && existingModel.UserId is null && existingModel.OriginalEmpId is not null;
        _isSelfServiceProfileEdit = isSelfServiceProfileEdit;

        InitializeComponent();

        Text = _isSelfServiceProfileEdit
            ? "Edit My Profile"
            : existingModel is null
                ? "Add Employee and Account"
                : _isCreateAccountForExistingEmployee
                    ? "Create Account for Employee"
                    : "Update Employee and Account";

        departmentComboBox.DataSource = departments.ToList();
        departmentComboBox.DisplayMember = nameof(Department.DepartmentName);
        departmentComboBox.ValueMember = nameof(Department.DepartmentId);
        roleComboBox.DataSource = Enum.GetValues<UserRole>();
        statusComboBox.DataSource = Enum.GetValues<AccountStatus>();

        securityAnswerLabel.Text = _isExistingAccount ? "Security Answer (blank to keep)" : "Security Answer";
        passwordLabel.Text = existingModel is null || _isCreateAccountForExistingEmployee
            ? "Password (blank uses drowssap)"
            : "Password (blank to keep)";

        saveButton.Click += (_, _) => SaveAndClose();
        LoadModel();
        ConfigureProfileEditMode();
    }

    public UserEditorModel? SavedModel { get; private set; }

    private void LoadModel()
    {
        empIdNumeric.Value = _model.EmpId > 0 ? _model.EmpId : 1008;
        firstNameTextBox.Text = _model.FirstName;
        middleNameTextBox.Text = _model.MiddleName;
        lastNameTextBox.Text = _model.LastName;
        cityTextBox.Text = _model.City;
        usernameTextBox.Text = _model.Username;
        emailTextBox.Text = _model.Email;
        securityQuestionTextBox.Text = _model.SecurityQuestion;
        departmentComboBox.SelectedValue = _model.DepartmentId == 0 ? ((Department)departmentComboBox.Items[0]!).DepartmentId : _model.DepartmentId;
        roleComboBox.SelectedItem = _model.Role;
        statusComboBox.SelectedItem = _model.Status;
        salaryNumeric.Value = _model.Salary <= 0 ? 1 : _model.Salary;
    }

    private void ConfigureProfileEditMode()
    {
        if (!_isSelfServiceProfileEdit)
        {
            return;
        }

        empIdNumeric.Enabled = false;
        departmentComboBox.Enabled = false;
        salaryNumeric.Enabled = false;
        roleComboBox.Enabled = false;
        statusComboBox.Enabled = false;
    }

    private void SaveAndClose()
    {
        SavedModel = new UserEditorModel
        {
            UserId = _model.UserId,
            OriginalEmpId = _model.OriginalEmpId,
            EmpId = (int)empIdNumeric.Value,
            FirstName = firstNameTextBox.Text,
            MiddleName = middleNameTextBox.Text,
            LastName = lastNameTextBox.Text,
            DepartmentId = (int)(departmentComboBox.SelectedValue ?? 0),
            Salary = salaryNumeric.Value,
            City = cityTextBox.Text,
            Username = usernameTextBox.Text,
            Email = emailTextBox.Text,
            Role = (UserRole)(roleComboBox.SelectedItem ?? UserRole.Staff),
            Status = (AccountStatus)(statusComboBox.SelectedItem ?? AccountStatus.Active),
            SecurityQuestion = securityQuestionTextBox.Text,
            SecurityAnswer = securityAnswerTextBox.Text,
            Password = passwordTextBox.Text,
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}

