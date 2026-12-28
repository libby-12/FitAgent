using FitAgent.Services;

namespace FitAgent.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var user = UserSession.CurrentUser;
        AdminContent.IsVisible = user?.IsAdmin == true;

        if (user == null)
        {
            AppNavigation.SignOut();
            return;
        }

        if (!user.IsAdmin)
            await Shell.Current.GoToAsync(AppNavigation.HomeRoute);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AdminContent.IsVisible = false;
    }
}
