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

    public HomeViewModel(User user)
    {
        _user = user;
        OpenProfileCommand = new Command(async () => await OpenProfileAsync(), () => !_isNavigating);
    }

    private async Task OpenProfileAsync()
    {
        if (_isNavigating) return;
        _isNavigating = true;
        ((Command)OpenProfileCommand).ChangeCanExecute();
        try
        {
            var parameters = new Dictionary<string, object> { ["user"] = _user };
            await Shell.Current.GoToAsync(AppNavigation.ProfileRoute, parameters);
        }
        finally
        {
            _isNavigating = false;
            ((Command)OpenProfileCommand).ChangeCanExecute();
        }
    }
}
