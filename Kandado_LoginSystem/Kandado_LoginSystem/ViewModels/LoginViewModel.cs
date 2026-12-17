using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    public const int MaxAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(1);

    private readonly IAuthService _auth;
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;
    private readonly AppState _state;

    private CancellationTokenSource? _lockoutCts;
    private bool _initialized;
    private bool _syncingTheme;

    [ObservableProperty]
    private bool _isDarkTheme;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _rememberEmail;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordIcon))]
    private bool _isPasswordHidden = true;

    public string PasswordIcon => IsPasswordHidden ? "icon_eye_off.png" : "icon_eye.png";

    private bool _transitioning;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLockoutMessage))]
    private string _lockoutMessage = string.Empty;

    [ObservableProperty]
    private bool _isLockedOut;

    public bool HasLockoutMessage => !string.IsNullOrEmpty(LockoutMessage);

    public LoginViewModel(
        IAuthService auth,
        ISettingsService settings,
        INavigationService navigation,
        AppState state)
    {
        _auth = auth;
        _settings = settings;
        _navigation = navigation;
        _state = state;
    }

    public void OnAppearing()
    {
        _state.ClearPending();
        ClearError();

        if (!_initialized)
        {
            _initialized = true;
            RememberEmail = _settings.RememberEmail;
            if (RememberEmail)
                Email = _settings.RememberedEmail;
        }

        if (Password.Length > 0)
            Password = string.Empty;

        _syncingTheme = true;
        IsDarkTheme = _settings.Theme == "dark";
        _syncingTheme = false;

        RefreshLockout();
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

    partial void OnIsLockedOutChanged(bool value)
    {
        LoginCommand.NotifyCanExecuteChanged();
    }

    protected override void OnBusyChanged(bool value)
    {
        LoginCommand.NotifyCanExecuteChanged();
    }

    private bool CanLogin() => !IsBusy && !IsLockedOut;

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        if (IsBusy || IsLockedOut)
            return;

        ClearError();

        var email = Email.Trim();

        if (!PasswordValidator.IsValidEmail(email))
        {
            ErrorMessage = "Enter a valid email address.";
            RequestShake();
            return;
        }

        if (string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Enter your password.";
            RequestShake();
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _auth.SignInAsync(email, Password);

            if (!result.IsSuccess)
            {
                if (result.ErrorKind == AuthErrorKind.InvalidCredentials)
                    RegisterFailure();

                ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.GenericErrorMessage;
                RequestShake();
                return;
            }

            _settings.FailedAttempts = 0;
            _settings.LockoutUntil = null;
            _settings.RememberEmail = RememberEmail;
            _settings.RememberedEmail = RememberEmail ? email : string.Empty;

            _state.ClearPending();
            _state.Flow = AuthFlow.LoginTwoFactor;
            _state.PendingEmail = email;
            _state.PendingUserId = result.UserId ?? string.Empty;
            _state.PendingAccessToken = result.AccessToken ?? string.Empty;
            _state.PendingName = result.FullName ?? string.Empty;

            var otp = await _auth.SendLoginCodeAsync(email);
            _state.Notice = otp.IsSuccess
                ? string.Empty
                : "We could not send the email code. You can still use your backup code.";

            await _navigation.GoToAsync("verifycode");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void RegisterFailure()
    {
        var attempts = _settings.FailedAttempts + 1;
        if (attempts >= MaxAttempts)
        {
            _settings.FailedAttempts = 0;
            _settings.LockoutUntil = DateTimeOffset.UtcNow.Add(LockoutDuration);
        }
        else
        {
            _settings.FailedAttempts = attempts;
        }

        RefreshLockout();
    }

    private void RefreshLockout()
    {
        var until = _settings.LockoutUntil;
        if (until is null || until <= DateTimeOffset.UtcNow)
        {
            _settings.LockoutUntil = null;
            IsLockedOut = false;
            LockoutMessage = string.Empty;
            return;
        }

        StartCountdown();
    }

    private void StartCountdown()
    {
        _lockoutCts?.Cancel();
        var cts = new CancellationTokenSource();
        _lockoutCts = cts;
        _ = RunCountdownAsync(cts.Token);
    }

    private async Task RunCountdownAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var until = _settings.LockoutUntil;
            var remaining = until is null ? TimeSpan.Zero : until.Value - DateTimeOffset.UtcNow;

            if (remaining <= TimeSpan.Zero)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    _settings.LockoutUntil = null;
                    IsLockedOut = false;
                    LockoutMessage = string.Empty;
                });
                return;
            }

            var seconds = (int)Math.Ceiling(remaining.TotalSeconds);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsLockedOut = true;
                LockoutMessage = $"Too many attempts. Try again in {seconds}s.";
            });

            try
            {
                await Task.Delay(250, ct);
            }
            catch (TaskCanceledException)
            {
                return;
            }
        }
    }

    [RelayCommand]
    private void TogglePassword()
    {
        IsPasswordHidden = !IsPasswordHidden;
    }

    [RelayCommand]
    private Task ForgotPasswordAsync() => _navigation.GoToAsync("forgotpassword");

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        if (_transitioning)
            return;

        _transitioning = true;
        try
        {
            await RequestTransitionAsync("up");
            await _navigation.GoToAsync("register", animate: false);
        }
        finally
        {
            _transitioning = false;
        }
    }

    [RelayCommand]
    private Task GoToTermsAsync() => _navigation.GoToAsync("terms");
}
