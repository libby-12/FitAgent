using FitAgent.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using FitAgent.Services;
using FitAgent.Views;

namespace FitAgent.ViewModels
{
    public class SignInViewModel : ViewModelBase
    {
        private DBMockup _db;
        private readonly INavigation _navigation;
        private bool _isSigningIn;

        private string _userName;
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName == value) return;
                _userName = value;
                SignInMessageVisible = false;
                OnPropertyChanged();
                ((Command)SignInCommand).ChangeCanExecute();
            }
        }

        private string _password;
        public string UserPassword
        {
            get => _password;
            set
            {
                if (_password == value) return;
                _password = value;
                SignInMessageVisible = false;
                OnPropertyChanged();
                ((Command)SignInCommand).ChangeCanExecute();
            }
        }

        private bool _keepMeSignedIn;
        public bool KeepMeSignedIn
        {
            get => _keepMeSignedIn;
            set
            {
                if (_keepMeSignedIn == value) return;
                _keepMeSignedIn = value;
                OnPropertyChanged();
            }
        }

        private string _loginMessage;
        public string LoginMessage
        {
            get => _loginMessage;
            set { _loginMessage = value; OnPropertyChanged(); }
        }

        private bool _signInMessageVisible;
        public bool SignInMessageVisible
        {
            get => _signInMessageVisible;
            set { _signInMessageVisible = value; OnPropertyChanged(); }
        }

        private Color _signInMessageColor;
        public Color SignInMessageColor
        {
            get => _signInMessageColor;
            set { _signInMessageColor = value; OnPropertyChanged(); }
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

        // Both the icon and accessibility description follow the same visibility state.
        public string PasswordIconCode => EntryAsPassword
            ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;

        public string PasswordToggleDescription => EntryAsPassword
            ? AppMessages.ShowPassword : AppMessages.HidePassword;


        public ICommand SignInCommand { get; }
        public ICommand TogglePasswordCommand { get; }

        public SignInViewModel(INavigation navigation)
        {
            _navigation = navigation;
            _userName = string.Empty;
            _password = string.Empty;
            _loginMessage = string.Empty;
            _signInMessageColor = Colors.Transparent;

            _db = new DBMockup();

            SignInCommand = new Command(OnSignIn, CanSignIn);
            TogglePasswordCommand = new Command(OnTogglePassword);
            NavigateToSignUpCommand = new Command(OnNavigateToSignUp);

            if ((App.Current as App)!.IsDebugMode)
            {
                UserName = "admin@mail.com";
                UserPassword = "admin";
            }
        }


        private bool CanSignIn()
        {
            return !_isSigningIn && !string.IsNullOrWhiteSpace(UserName) && !string.IsNullOrWhiteSpace(UserPassword);
        }

        private void OnSignIn()
        {
            if (!CanSignIn()) return;
            _isSigningIn = true;
            ((Command)SignInCommand).ChangeCanExecute();
            try
            {
                UserName = AuthInput.NormalizeEmail(UserName);
                var user = _db.FindUser(UserName, UserPassword);
                if (user == null)
                {
                    LoginMessage = AppMessages.SignInError;
                    SignInMessageColor = Colors.OrangeRed;
                    SignInMessageVisible = true;
                    return;
                }

                AppNavigation.EnterMainArea(user);
            }
            finally
            {
                _isSigningIn = false;
                ((Command)SignInCommand).ChangeCanExecute();
            }
        }

        private void OnTogglePassword()
        {
            EntryAsPassword = !EntryAsPassword;
        }

        // Clear the form when leaving the page.
        public void ResetForm()
        {
            UserName = string.Empty;
            UserPassword = string.Empty;
            KeepMeSignedIn = false;
            EntryAsPassword = true;
            SignInMessageVisible = false;
        }
        public ICommand NavigateToSignUpCommand { get; }

        private async void OnNavigateToSignUp()
        {
            if (_navigation.NavigationStack.LastOrDefault() is SignIn)
                await _navigation.PushAsync(new SignUp());
        }
    }
}
