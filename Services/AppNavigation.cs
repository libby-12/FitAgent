using FitAgent.Models;
using FitAgent.Views;

namespace FitAgent.Services;

public static class AppNavigation
{
    public const string HomeRoute = "//Main/HomeTab/HomePage";
    public const string HistoryRoute = "//Main/HistoryTab/HistoryPage";
    public const string ProfileRoute = "//Main/ProfileTab/UserProfile";

    public const string AdminRoute = "//Main/AdminTab/AdminPage";

    private static Window AppWindow => Application.Current!.Windows[0];

    public static NavigationPage CreateSignInArea() => new(new SignIn());

    public static void EnterMainArea(User user)
    {
        UserSession.SignIn(user);
        AppWindow.Page = new AppShell();
    }

    public static void SignOut()
    {
        UserSession.SignOut();
        // Replace the whole authenticated area, including its navigation history.
        AppWindow.Page = CreateSignInArea();
    }
}
