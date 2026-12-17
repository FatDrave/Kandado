using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class WelcomeViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;

    public IReadOnlyList<WelcomeSlide> Slides { get; } = new[]
    {
        new WelcomeSlide("welcome_lock.png", "Welcome to Kandado", "A simple and secure way to sign in to your account."),
        new WelcomeSlide("welcome_mail.png", "Verify Every Sign-In", "Each sign-in uses a 6-digit code sent to your email."),
        new WelcomeSlide("welcome_backup.png", "Backup Code", "Get a one-time backup code when you create your account. Use it if you cannot get the email code.")
    };

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLastSlide))]
    [NotifyPropertyChangedFor(nameof(NextButtonText))]
    [NotifyPropertyChangedFor(nameof(SlideCounter))]
    private int _position;

    public bool IsLastSlide => Position == Slides.Count - 1;
    public string NextButtonText => IsLastSlide ? "Get Started" : "Next";
    public string SlideCounter => $"{Position + 1} / {Slides.Count}";

    [ObservableProperty]
    private bool _isDarkTheme;

    private bool _syncingTheme;

    public WelcomeViewModel(ISettingsService settings, INavigationService navigation)
    {
        _settings = settings;
        _navigation = navigation;

        _syncingTheme = true;
        IsDarkTheme = settings.Theme == "dark";
        _syncingTheme = false;
    }

    public void OnAppearing()
    {
        _syncingTheme = true;
        IsDarkTheme = _settings.Theme == "dark";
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

    [RelayCommand]
    private async Task NextAsync()
    {
        if (!IsLastSlide)
        {
            Position++;
            return;
        }

        await FinishAsync();
    }

    [RelayCommand]
    private async Task SkipAsync()
    {
        await FinishAsync();
    }

    private async Task FinishAsync()
    {
        _settings.SetFirstRunDone();
        await _navigation.GoToAsync("//login");
    }
}
