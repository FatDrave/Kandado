using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class VerifyCodePage : ContentPage
{
    private readonly VerifyCodeViewModel _viewModel;

    public VerifyCodePage(VerifyCodeViewModel viewModel)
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
