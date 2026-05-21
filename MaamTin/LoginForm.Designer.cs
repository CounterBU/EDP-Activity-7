namespace MaamTin;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;
    private TableLayoutPanel loginLayoutPanel = null!;
    private Label titleLabel = null!;
    private TextBox usernameTextBox = null!;
    private TextBox passwordTextBox = null!;
    private Button loginButton = null!;
    private Button forgotPasswordButton = null!;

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
        loginLayoutPanel = new TableLayoutPanel();
        titleLabel = new Label();
        usernameTextBox = new TextBox();
        passwordTextBox = new TextBox();
        loginButton = new Button();
        forgotPasswordButton = new Button();
        loginLayoutPanel.SuspendLayout();
        SuspendLayout();
        // 
        // loginLayoutPanel
        // 
        loginLayoutPanel.ColumnCount = 1;
        loginLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        loginLayoutPanel.Controls.Add(titleLabel, 0, 0);
        loginLayoutPanel.Controls.Add(passwordTextBox, 0, 4);
        loginLayoutPanel.Controls.Add(loginButton, 0, 5);
        loginLayoutPanel.Controls.Add(forgotPasswordButton, 0, 6);
        loginLayoutPanel.Controls.Add(usernameTextBox, 0, 3);
        loginLayoutPanel.Dock = DockStyle.Fill;
        loginLayoutPanel.Location = new Point(0, 0);
        loginLayoutPanel.Name = "loginLayoutPanel";
        loginLayoutPanel.Padding = new Padding(30);
        loginLayoutPanel.RowCount = 7;
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.RowStyles.Add(new RowStyle());
        loginLayoutPanel.Size = new Size(420, 340);
        loginLayoutPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 62, 108);
        titleLabel.Location = new Point(33, 30);
        titleLabel.Margin = new Padding(3, 0, 3, 10);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(327, 32);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "LeVogue Information System";
        // 
        // usernameTextBox
        // 
        usernameTextBox.Location = new Point(33, 72);
        usernameTextBox.Margin = new Padding(3, 0, 3, 12);
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.PlaceholderText = "Username";
        usernameTextBox.Size = new Size(260, 23);
        usernameTextBox.TabIndex = 3;
        // 
        // passwordTextBox
        // 
        passwordTextBox.Location = new Point(33, 107);
        passwordTextBox.Margin = new Padding(3, 0, 3, 14);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.PlaceholderText = "Password";
        passwordTextBox.Size = new Size(260, 23);
        passwordTextBox.TabIndex = 4;
        passwordTextBox.UseSystemPasswordChar = true;
        // 
        // loginButton
        // 
        loginButton.BackColor = Color.FromArgb(24, 62, 108);
        loginButton.FlatAppearance.BorderSize = 0;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.ForeColor = Color.White;
        loginButton.Location = new Point(33, 144);
        loginButton.Margin = new Padding(3, 0, 3, 10);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(260, 36);
        loginButton.TabIndex = 5;
        loginButton.Text = "Sign In";
        loginButton.UseVisualStyleBackColor = false;
        // 
        // forgotPasswordButton
        // 
        forgotPasswordButton.FlatStyle = FlatStyle.Flat;
        forgotPasswordButton.Location = new Point(33, 190);
        forgotPasswordButton.Margin = new Padding(3, 0, 3, 0);
        forgotPasswordButton.Name = "forgotPasswordButton";
        forgotPasswordButton.Size = new Size(260, 34);
        forgotPasswordButton.TabIndex = 6;
        forgotPasswordButton.Text = "Forgot Password?";
        forgotPasswordButton.UseVisualStyleBackColor = true;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(420, 340);
        Controls.Add(loginLayoutPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "LeVogue Information System - Login";
        loginLayoutPanel.ResumeLayout(false);
        loginLayoutPanel.PerformLayout();
        ResumeLayout(false);
    }
}

