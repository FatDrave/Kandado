using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class SetNewPasswordPage : ContentPage
{
    private readonly SetNewPasswordViewModel _viewModel;

    public SetNewPasswordPage(SetNewPasswordViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }
}
