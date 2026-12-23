using FitAgent.Services;

namespace FitAgent.Views;

public partial class HistoryPage : ContentPage
{
    public HistoryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (UserSession.CurrentUser == null)
            AppNavigation.SignOut();
    }
}
