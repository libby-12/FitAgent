using FitAgent.Services;
using FitAgent.ViewModels;

namespace FitAgent;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        BindingContext = new AppShellViewModel();
        MainMenu.BindingContext = BindingContext;
        Navigating += OnShellNavigating;
    }

    private void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        // Every destination in this Shell belongs to the signed-in area.
        if (!e.CanCancel) return;

        var user = UserSession.CurrentUser;
        var segments = e.Target.Location.OriginalString.Split('?')[0]
            .Split('/', StringSplitOptions.RemoveEmptyEntries);
        bool isAdminDestination = segments.Contains("AdminTab") || segments.Contains("AdminPage");

        // Hiding the tab is not a substitute for checking navigation permission.
        if (user == null || (isAdminDestination && !user.IsAdmin))
            e.Cancel();
    }
}
