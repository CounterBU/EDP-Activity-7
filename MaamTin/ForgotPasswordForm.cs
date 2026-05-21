namespace MaamTin;

public sealed partial class ForgotPasswordForm : Form
{
    private readonly AppDataService _dataService;

    public ForgotPasswordForm()
        : this(new AppDataService(), string.Empty)
    {
    }

    public ForgotPasswordForm(AppDataService dataService, string username)
    {
        _dataService = dataService;

        InitializeComponent();

        usernameTextBox.Text = username.Trim();
        loadQuestionButton.Click += (_, _) => LoadQuestion();
        resetPasswordButton.Click += (_, _) => RecoverPassword();
    }

    private void LoadQuestion()
    {
        var question = _dataService.GetSecurityQuestion(usernameTextBox.Text);
        if (string.IsNullOrWhiteSpace(question))
        {
            MessageBox.Show(this, "No account was found for that username.", "Account Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            securityQuestionTextBox.Clear();
            return;
        }

        securityQuestionTextBox.Text = question;
    }

    private void RecoverPassword()
    {
        if (string.IsNullOrWhiteSpace(securityQuestionTextBox.Text))
        {
            MessageBox.Show(this, "Load the security question first.", "Recovery Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (newPasswordTextBox.Text != confirmPasswordTextBox.Text)
        {
            MessageBox.Show(this, "The password confirmation does not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _dataService.RecoverPassword(usernameTextBox.Text, securityAnswerTextBox.Text, newPasswordTextBox.Text);
            MessageBox.Show(this, "Password updated successfully. You can now sign in with the new password.", "Recovery Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Recovery Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

