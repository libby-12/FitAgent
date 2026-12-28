using FitAgent.Helper;
using FitAgent.Services;
using System.Windows.Input;

namespace FitAgent.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    private bool _isNavigating;

    public bool IsAdmin => UserSession.CurrentUser?.IsAdmin == true;
    public string HomeIcon => FontHelper.HOME_ICON;
    public string HistoryIcon => FontHelper.HISTORY_ICON;
    public string AccountIcon => FontHelper.ACCOUNT_ICON;
    public string AdminIcon => FontHelper.ADMIN_ICON;
    public string ExitIcon => FontHelper.LOGOUT_ICON;

    public ICommand NavigateToHomePageCommand { get; }
    public ICommand NavigateToHistoryPageCommand { get; }
    public ICommand NavigateToAccountPageCommand { get; }
    public ICommand NavigateToAdminPageCommand { get; }
    public ICommand LogoutCommand { get; }

    public AppShellViewModel()
    {
        NavigateToHomePageCommand = new Command(async () => await NavigateAsync(AppNavigation.HomeRoute));
        NavigateToHistoryPageCommand = new Command(async () => await NavigateAsync(AppNavigation.HistoryRoute));
        NavigateToAccountPageCommand = new Command(async () => await NavigateAsync(AppNavigation.ProfileRoute));
        NavigateToAdminPageCommand = new Command(async () =>
        {
            if (IsAdmin)
                await NavigateAsync(AppNavigation.AdminRoute);
        });
        LogoutCommand = new Command(Logout);
    }

    private async Task NavigateAsync(string route)
    {
        if (_isNavigating || UserSession.CurrentUser == null) return;
        _isNavigating = true;
        try
        {
            await Shell.Current.GoToAsync(route);
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Logout()
    {
        if (!_isNavigating && UserSession.CurrentUser != null)
            AppNavigation.SignOut();
    }
}
