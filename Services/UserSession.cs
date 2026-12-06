using FitAgent.Models;

namespace FitAgent.Services;

// This session exists only while the app process is running.
public static class UserSession
{
    public static User? CurrentUser { get; private set; }

    public static void SignIn(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        CurrentUser = user;
    }

    public static void SignOut()
    {
        CurrentUser = null;
    }
}
