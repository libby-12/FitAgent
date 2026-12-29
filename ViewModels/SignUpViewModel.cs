using FitAgent.Helper;
using FitAgent.Models;
using FitAgent.Services;
using FitAgent.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FitAgent.ViewModels
{
    public class SignUpViewModel : ViewModelBase
    {
        private readonly DBMockup _db;
        private readonly TrainingProfileViewModel _trainingDraft;
        private bool _openingProfile;
        private readonly INavigation _navigation;

        private string _firstName = string.Empty;
        public string FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName == value) return;
                _firstName = value;
                SignUpMessageVisible = false;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        private string _lastName = string.Empty;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName == value) return;
                _lastName = value;
                SignUpMessageVisible = false;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName == value) return;
                _userName = value;
                SignUpMessageVisible = false;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowEmailError));
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        private string _userPassword = string.Empty;
        public string UserPassword
        {
            get => _userPassword;
            set
            {
                if (_userPassword == value) return;
                _userPassword = value;
                SignUpMessageVisible = false;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowPasswordError));
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        public bool ShowPasswordError => !string.IsNullOrEmpty(UserPassword)
            && !AuthInput.IsPasswordValid(UserPassword);

        private bool _isEmailValid;
        public bool IsEmailValid
        {
            get => _isEmailValid;
            set
            {
                if (_isEmailValid == value) return;
                _isEmailValid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowEmailError));
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        public bool ShowEmailError => !string.IsNullOrWhiteSpace(UserName) && !IsEmailValid;

        private string _signUpMessage = string.Empty;
        public string SignUpMessage
        {
            get => _signUpMessage;
            set { _signUpMessage = value; OnPropertyChanged(); }
        }

        private bool _signUpMessageVisible;
        public bool SignUpMessageVisible
        {
            get => _signUpMessageVisible;
            set { _signUpMessageVisible = value; OnPropertyChanged(); }
        }

        private Color _signUpMessageColor = Colors.Transparent;
        public Color SignUpMessageColor
        {
            get => _signUpMessageColor;
            set { _signUpMessageColor = value; OnPropertyChanged(); }
        }

        private bool _entryAsPassword = true;
        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword == value) return;
                _entryAsPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PasswordIconCode));
                OnPropertyChanged(nameof(PasswordToggleDescription));
            }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set
            {
                if (_phone == value) return;
                _phone = value;
                SignUpMessageVisible = false;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowPhoneError));
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }

        public bool ShowPhoneError => !string.IsNullOrWhiteSpace(Phone) && !AuthInput.IsPhoneValid(Phone);

        private string? _userImageBase64;
        public string? UserImageBase64
        {
            get => _userImageBase64;
            set
            {
                if (_userImageBase64 == value) return;
                _userImageBase64 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(UserImageSource));
            }
        }

        // The default image is an app resource, not a copy stored for each user.
        public ImageSource UserImageSource => string.IsNullOrEmpty(UserImageBase64)
            ? ImageSource.FromFile("userprofilepic.png")
            : ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(UserImageBase64)));

        // Both the icon and accessibility description follow the same visibility state.
        public string PasswordIconCode => EntryAsPassword
            ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;

        public string PasswordToggleDescription => EntryAsPassword
            ? AppMessages.ShowPassword : AppMessages.HidePassword;

        public ICommand SignUpCommand { get; }
        public ICommand TogglePasswordCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            _db = new DBMockup();
            _trainingDraft = new TrainingProfileViewModel(navigation, CompleteRegistration);
            SignUpCommand = new Command(OnSignUp, CanSignUp);
            TogglePasswordCommand = new Command(OnTogglePassword);
            NavigateToSignInCommand = new Command(OnNavigateToSignIn);

            if ((App.Current as App)!.IsDebugMode)
            {
                FirstName = "Libby";
                LastName = "Segev";
                UserName = "hello@com.gmail";
                UserPassword = "123456";
                Phone = "0546104227";
            }
        }

        private bool CanSignUp()
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(UserName) &&
                   AuthInput.IsPasswordValid(UserPassword) &&
                   AuthInput.IsPhoneValid(Phone) &&
                   IsEmailValid;
        }

        private async void OnSignUp()
        {
            if (_openingProfile || !CanSignUp()) return;
            UserName = AuthInput.NormalizeEmail(UserName);
            if (_db.EmailExists(UserName))
            {
                SignUpMessage = AppMessages.EmailAlreadyExists;
                SignUpMessageColor = Colors.OrangeRed;
                SignUpMessageVisible = true;
                return;
            }

            // Keep both drafts until the user finishes or leaves registration.
            _openingProfile = true;
            try
            {
                EntryAsPassword = true;
                await _navigation.PushAsync(new TrainingProfilePage(_trainingDraft));
            }
            finally
            {
                _openingProfile = false;
            }
        }

        private void CompleteRegistration(TrainingProfile profile)
        {
            var newUser = new User
            {
                FirstName = FirstName,
                LastName = LastName,
                UEmail = UserName,
                UPassword = UserPassword,
                Phone = AuthInput.NormalizePhone(Phone),
                UserImageBase64 = UserImageBase64,
                TrainingProfile = profile
            };

            _db.AddUser(newUser);
            AppNavigation.EnterMainArea(newUser);
        }

        private void OnTogglePassword()
        {
            EntryAsPassword = !EntryAsPassword;
        }

        public ICommand NavigateToSignInCommand { get; }

        private async void OnNavigateToSignIn()
        {
            if (_navigation.NavigationStack.LastOrDefault() is SignUp)
                await _navigation.PopAsync();
        }
    }
}
