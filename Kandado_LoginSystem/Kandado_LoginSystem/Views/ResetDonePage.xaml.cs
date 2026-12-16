using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class ResetDonePage : ContentPage
{
    public ResetDonePage(ResetDoneViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
