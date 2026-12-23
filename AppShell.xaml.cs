using FitAgent.Services;

namespace FitAgent;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Navigating += OnShellNavigating;
    }

    private void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        // Every destination in this Shell belongs to the signed-in area.
        if (UserSession.CurrentUser == null && e.CanCancel)
            e.Cancel();
    }
}
