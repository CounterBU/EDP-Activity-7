namespace MaamTin;

public sealed partial class LoginForm : Form
{
    private readonly AppDataService _dataService;

    public LoginForm()
        : this(new AppDataService())
    {
    }

    public LoginForm(AppDataService dataService)
    {
        _dataService = dataService;
        AuthenticatedUser = null;

        InitializeComponent();

        AcceptButton = loginButton;
        loginButton.Click += (_, _) => AttemptLogin();
        forgotPasswordButton.Click += (_, _) => OpenRecoveryDialog();
    }

    public UserAccount? AuthenticatedUser { get; private set; }

    private void AttemptLogin()
    {
        var user = _dataService.Authenticate(usernameTextBox.Text, passwordTextBox.Text);
        if (user is null)
        {
            MessageBox.Show(this, "Invalid credentials or account is inactive.", "Sign In Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        AuthenticatedUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OpenRecoveryDialog()
    {
        using var recoveryForm = new ForgotPasswordForm(_dataService, usernameTextBox.Text);
        recoveryForm.ShowDialog(this);
    }
}

