using FitAgent.Models;
using FitAgent.Services;
using FitAgent.Views;
using System.Windows.Input;

namespace FitAgent.ViewModels;

public class UserProfileViewModel : ViewModelBase
{
    private readonly User _user;

    private readonly INavigation _navigation;
    private bool _openingEditor;

    public TrainingProfile? Profile => _user.TrainingProfile;
    public bool HasProfile => Profile != null;
    public bool NeedsProfile => !HasProfile;
    public string EditText => HasProfile ? "Edit Training Profile" : "Complete Training Profile";
    public string WeightText => Profile?.WeightKg is decimal kg ? $"{kg:0.#} kg" : "Not provided";
    public string LimitationsText => Profile is { Limitations.Length: > 0 } profile
        ? string.Join(", ", profile.Limitations.Select(name =>
            name == "Other" ? $"Other — {profile.OtherDetails}" : name))
        : "None";

    public ICommand EditTrainingCommand { get; }

    private async void OpenTrainingEditor()
    {
        if (_openingEditor || !ReferenceEquals(_user, UserSession.CurrentUser)) return;
        _openingEditor = true;
        try
        {
            var draft = new TrainingProfileViewModel(_navigation, _user);
            await _navigation.PushModalAsync(new TrainingProfilePage(draft));
        }
        finally
        {
            _openingEditor = false;
        }
    }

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

    public ICommand NavigateHomeCommand { get; }

    public UserProfileViewModel(User user, INavigation navigation)
    {
        _user = user;
        _navigation = navigation;
        EditTrainingCommand = new Command(OpenTrainingEditor);
        NavigateHomeCommand = new Command(async () => await Shell.Current.GoToAsync(AppNavigation.HomeRoute));
    }
}
