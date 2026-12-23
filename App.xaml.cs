using Microsoft.Extensions.DependencyInjection;

namespace FitAgent
{
    public partial class App : Application
    {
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