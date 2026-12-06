using FitAgent.Services;
using FitAgent.ViewModels;

namespace FitAgent.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var user = UserSession.CurrentUser;
        if (user == null)
        {
            BindingContext = null;
            await Shell.Current.GoToAsync("//SignIn");
            return;
        }

        // Reload the current user's photo when returning from the profile.
        BindingContext = new HomeViewModel(user);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        BindingContext = null;
    }
}
