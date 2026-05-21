namespace MaamTin;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dataService = new AppDataService();
        while (true)
        {
            using var loginForm = new LoginForm(dataService);
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser is null)
            {
                return;
            }

            using var mainForm = new MainForm(dataService, loginForm.AuthenticatedUser);
            Application.Run(mainForm);

            if (!mainForm.RequestLogout)
            {
                return;
            }
        }
    }
}

