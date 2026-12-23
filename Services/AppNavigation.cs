using FitAgent.Models;
using FitAgent.Views;

namespace FitAgent.Services;

public static class AppNavigation
{
    public const string HomeRoute = "//Main/HomeTab/HomePage";
    public const string ProfileRoute = "//Main/ProfileTab/UserProfile";

    private static Window AppWindow => Application.Current!.Windows[0];

    public static NavigationPage CreateSignInArea() => new(new SignIn());

    public static async Task OpenSignUpAsync()
    {
        if (AppWindow.Page is NavigationPage navigationPage
            && navigationPage.CurrentPage is SignIn)
            await navigationPage.Navigation.PushAsync(new SignUp());
    }

    public static async Task ReturnToSignInAsync()
    {
        if (AppWindow.Page is NavigationPage navigationPage
            && navigationPage.CurrentPage is SignUp)
            await navigationPage.Navigation.PopAsync();
    }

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
