using FitAgent.Services;

namespace FitAgent.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    public bool IsAdmin => UserSession.CurrentUser?.IsAdmin == true;
}
