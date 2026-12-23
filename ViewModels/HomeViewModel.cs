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
        SignOutCommand = new Command(SignOut, () => !_isNavigating);
        OpenProfileCommand = new Command(async () => await OpenProfileAsync(), () => !_isNavigating);
    }

    private async Task OpenProfileAsync()
    {
        if (_isNavigating) return;
        _isNavigating = true;
        RefreshNavigationCommands();
        try
        {
            var parameters = new Dictionary<string, object> { ["user"] = _user };
            await Shell.Current.GoToAsync(AppNavigation.ProfileRoute, parameters);
        }
        finally
        {
            _isNavigating = false;
            RefreshNavigationCommands();
        }
    }

    private void SignOut()
    {
        if (_isNavigating) return;
        _isNavigating = true;
        RefreshNavigationCommands();
        try
        {
            AppNavigation.SignOut();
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
