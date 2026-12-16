using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class AccountCreatedPage : ContentPage
{
    private readonly AccountCreatedViewModel _viewModel;

    public AccountCreatedPage(AccountCreatedViewModel viewModel)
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
