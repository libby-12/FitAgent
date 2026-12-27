using Microsoft.Extensions.DependencyInjection;

namespace FitAgent
{
    public partial class App : Application
    {
        public bool IsDebugMode
        {
            get
            {
#if DEBUG
                return true;
#else
                return false;
#endif
            }
        }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(Services.AppNavigation.CreateSignInArea()) { Title = "FitAgent" };
        }
    }
}