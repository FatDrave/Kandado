using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class ResetDoneViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    public ResetDoneViewModel(INavigationService navigation)
    {
        _navigation = navigation;
    }

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        await _navigation.GoToAsync("//login");
    }
}
