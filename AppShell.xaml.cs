namespace FitAgent
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Navigating += OnShellNavigating;
        }

        private void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
        {
            if (e.Target.Location.OriginalString.Contains("UserProfile", StringComparison.Ordinal)
                && Services.UserSession.CurrentUser == null && e.CanCancel)
            {
                e.Cancel();
            }
        }
    }
}
