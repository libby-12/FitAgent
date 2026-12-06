using FitAgent.Models;
using FitAgent.Services;
using System.Windows.Input;

namespace FitAgent.ViewModels;

public class UserProfileViewModel : ViewModelBase
{
    private readonly User _user;
    private bool _isSigningOut;

    public string FullName => $"{_user.FirstName} {_user.LastName}".Trim();
    public string Email => _user.UEmail;
    public string Phone => _user.Phone;

    public string? UserImageBase64
    {
        get => _user.UserImageBase64;
        set
        {
            if (_user.UserImageBase64 == value) return;
            _user.UserImageBase64 = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(UserImageSource));
        }
    }

    public ImageSource UserImageSource => string.IsNullOrEmpty(UserImageBase64)
        ? ImageSource.FromFile("userprofilepic.png")
        : ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(UserImageBase64)));

    public ICommand SignOutCommand { get; }
    public ICommand NavigateHomeCommand { get; }

    public UserProfileViewModel(User user)
    {
        _user = user;
        NavigateHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
        SignOutCommand = new Command(async () => await OnSignOutAsync(), () => !_isSigningOut);
    }

    private async Task OnSignOutAsync()
    {
        if (_isSigningOut) return;
        _isSigningOut = true;
        ((Command)SignOutCommand).ChangeCanExecute();
        try
        {
            UserSession.SignOut();
            await Shell.Current.GoToAsync("//SignIn");
        }
        finally
        {
            _isSigningOut = false;
            ((Command)SignOutCommand).ChangeCanExecute();
        }
    }
}
