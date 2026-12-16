using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;
    private readonly AppState _state;

    private bool _loading;

    [ObservableProperty]
    private string _greeting = "Hello!";

    [ObservableProperty]
    private bool _isDarkTheme;

    public HomeViewModel(ISettingsService settings, INavigationService navigation, AppState state)
    {
        _settings = settings;
        _navigation = navigation;
        _state = state;
    }

    public void OnAppearing()
    {
        ClearError();

        var name = !string.IsNullOrWhiteSpace(_state.DisplayName)
            ? _state.DisplayName
            : _settings.DisplayName;

        Greeting = string.IsNullOrWhiteSpace(name) ? "Hello!" : $"Hello, {name}!";

        _loading = true;
        IsDarkTheme = _settings.Theme == "dark";
        _loading = false;
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        if (_loading)
            return;

        var theme = value ? "dark" : "light";
        _settings.SetTheme(theme);
        App.ApplyTheme(theme);
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        _state.ClearPending();
        _state.DisplayName = string.Empty;
        await _navigation.GoToAsync("//login");
    }
}
