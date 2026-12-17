using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class WelcomePage : ContentPage
{
    private readonly WelcomeViewModel _viewModel;

    public WelcomePage(WelcomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
        RootGrid.Opacity = 0;
        _ = RootGrid.FadeTo(1, 240, Easing.CubicOut);
    }
}
