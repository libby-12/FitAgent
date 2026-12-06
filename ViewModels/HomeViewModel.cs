using FitAgent.Models;
using FitAgent.Services;
using System.Windows.Input;

namespace FitAgent.ViewModels;

public class HomeViewModel : ViewModelBase
{
    private readonly User _user;
    private bool _isNavigating;

    public string FirstName => _user.FirstName;

    public ImageSource UserImageSource => string.IsNullOrEmpty(_user.UserImageBase64)
        ? ImageSource.FromFile("userprofilepic.png")
        : ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(_user.UserImageBase64)));

    public ICommand OpenProfileCommand { get; }
    public ICommand SignOutCommand { get; }

    public HomeViewModel(User user)
    {
        _user = user;
        SignOutCommand = new Command(async () => await SignOutAsync(), () => !_isNavigating);
        OpenProfileCommand = new Command(async () => await OpenProfileAsync(), () => !_isNavigating);
    }

    private async Task OpenProfileAsync()
    {
        if (_isNavigating) return;
        _isNavigating = true;
        RefreshNavigationCommands();
        try
        {
            await Shell.Current.GoToAsync("//UserProfile");
        }
        finally
        {
            _isNavigating = false;
            RefreshNavigationCommands();
        }
    }

    private async Task SignOutAsync()
    {
        if (_isNavigating) return;
        _isNavigating = true;
        RefreshNavigationCommands();
        try
        {
            UserSession.SignOut();
            await Shell.Current.GoToAsync("//SignIn");
        }
        finally
        {
            _isNavigating = false;
            RefreshNavigationCommands();
        }
    }

    // Do not start sign-out and profile navigation at the same time.
    private void RefreshNavigationCommands()
    {
        ((Command)OpenProfileCommand).ChangeCanExecute();
        ((Command)SignOutCommand).ChangeCanExecute();
    }
}
