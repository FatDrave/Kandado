using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class TermsPage : ContentPage
{
    public TermsPage(TermsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
