using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class SplashViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private string _brandText = "KANDADO";

    [ObservableProperty]
    private bool _isDarkTheme;

    private bool _syncingTheme;

    public SplashViewModel(ISettingsService settings, INavigationService navigation)
    {
        _settings = settings;
        _navigation = navigation;

        _syncingTheme = true;
        IsDarkTheme = settings.Theme == "dark";
        _syncingTheme = false;
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        if (_syncingTheme)
            return;

        var theme = value ? "dark" : "light";
        _settings.SetTheme(theme);
        App.ApplyTheme(theme);
    }

    [RelayCommand]
    private void ToggleTheme() => IsDarkTheme = !IsDarkTheme;

    public async Task StartAsync()
    {
        await Task.Delay(1800);

        if (_settings.IsFirstRun)
            await _navigation.GoToAsync("welcome", animate: false);
        else
            await _navigation.GoToAsync("//login", animate: false);
    }
}
