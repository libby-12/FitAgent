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
            var routeSegments = e.Target.Location.OriginalString.Split('?', '#')[0]
                .Split('/', StringSplitOptions.RemoveEmptyEntries);
            bool requiresSignIn = routeSegments.Any(segment => segment is "HomePage" or "UserProfile");
            if (requiresSignIn && Services.UserSession.CurrentUser == null && e.CanCancel)
            {
                e.Cancel();
            }
        }
    }
}
