using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class TermsViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    public TermsViewModel(INavigationService navigation)
    {
        _navigation = navigation;
    }

    [RelayCommand]
    private Task GoBackAsync() => _navigation.GoBackAsync();
}
