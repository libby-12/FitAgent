using FitAgent.ViewModels;

namespace FitAgent.Views;

public partial class TrainingProfilePage : ContentPage
{
    public TrainingProfilePage(TrainingProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
