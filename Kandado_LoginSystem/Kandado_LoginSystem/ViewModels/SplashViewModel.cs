using CommunityToolkit.Mvvm.ComponentModel;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class SplashViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private string _brandText = "KANDADO";

    public SplashViewModel(ISettingsService settings, INavigationService navigation)
    {
        _settings = settings;
        _navigation = navigation;
    }

    public async Task StartAsync()
    {
        await Task.Delay(1800);

        if (_settings.IsFirstRun)
            await _navigation.GoToAsync("welcome");
        else
            await _navigation.GoToAsync("//login");
    }
}
