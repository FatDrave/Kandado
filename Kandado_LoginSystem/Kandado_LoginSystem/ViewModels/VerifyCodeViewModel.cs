using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class VerifyCodeViewModel : BaseViewModel
{
    private const int ResendSeconds = 59;

    private readonly IAuthService _auth;
    private readonly IProfileService _profile;
    private readonly INavigationService _navigation;
    private readonly ISettingsService _settings;
    private readonly AppState _state;

    private CancellationTokenSource? _resendCts;

    [ObservableProperty]
    private string _title = "Verify Your Email";

    [ObservableProperty]
    private string _subtitle = string.Empty;

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private string _backupCode = string.Empty;

    [ObservableProperty]
    private bool _isBackupMode;

    [ObservableProperty]
    private bool _canUseBackupCode;

    [ObservableProperty]
    private bool _isCodeMode = true;

    [ObservableProperty]
    private string _resendText = "Resend code";

    [ObservableProperty]
    private bool _canResend = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNotice))]
    private string _notice = string.Empty;

    [ObservableProperty]
    private string _buttonText = "Verify & Continue";

    [ObservableProperty]
    private string _toggleModeText = "Use backup code instead";

    public bool HasNotice => !string.IsNullOrEmpty(Notice);

    public VerifyCodeViewModel(
        IAuthService auth,
        IProfileService profile,
        INavigationService navigation,
        ISettingsService settings,
        AppState state)
    {
        _auth = auth;
        _profile = profile;
        _navigation = navigation;
        _settings = settings;
        _state = state;
    }

    public void OnAppearing()
    {
        ClearError();
        Code = string.Empty;
        BackupCode = string.Empty;
        IsBackupMode = false;
        IsCodeMode = true;
        ButtonText = "Verify & Continue";
        ToggleModeText = "Use backup code instead";
        Notice = _state.Notice;
        _state.Notice = string.Empty;

        CanUseBackupCode = _state.Flow == AuthFlow.LoginTwoFactor;

        switch (_state.Flow)
        {
            case AuthFlow.Signup:
                Title = "Verify Your Email";
                Subtitle = $"We sent a 6-digit code to {_state.PendingEmail}.";
                break;
            case AuthFlow.LoginTwoFactor:
                Title = "Two-Step Verification";
                Subtitle = $"Enter the 6-digit code sent to {_state.PendingEmail}, or use your backup code.";
                break;
            case AuthFlow.Recovery:
                Title = "Verify Code";
                Subtitle = $"If {_state.PendingEmail} is registered, we sent a 6-digit code to it.";
                break;
            default:
                Title = "Verify Code";
                Subtitle = "Enter the 6-digit code.";
                break;
        }

        if (SupabaseAuthService.IsLocalTestAccount(_state.PendingEmail))
            Notice = $"Test mode: use code {LocalSecrets.TestCode}.";

        StartResendCountdown();
    }

    [RelayCommand]
    private async Task VerifyAsync()
    {
        if (IsBusy)
            return;

        ClearError();

        if (IsBackupMode)
        {
            await VerifyBackupAsync();
            return;
        }

        var code = Code.Trim();
        if (code.Length != 6 || !code.All(char.IsDigit))
        {
            ErrorMessage = "Enter the 6-digit code.";
            RequestShake();
            return;
        }

        IsBusy = true;
        try
        {
            var flow = _state.Flow;
            AuthResult result;

            switch (flow)
            {
                case AuthFlow.Signup:
                    result = await _auth.VerifySignupAsync(_state.PendingEmail, code);
                    break;
                case AuthFlow.LoginTwoFactor:
                    result = await _auth.VerifyLoginCodeAsync(_state.PendingEmail, code);
                    break;
                case AuthFlow.Recovery:
                    result = await _auth.VerifyRecoveryCodeAsync(_state.PendingEmail, code);
                    break;
                default:
                    result = AuthResult.Fail(AuthErrorKind.Unknown, SupabaseAuthService.GenericErrorMessage);
                    break;
            }

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.InvalidCodeMessage;
                RequestShake();
                return;
            }

            if (flow == AuthFlow.Signup)
                await FinishSignupAsync(result);
            else if (flow == AuthFlow.LoginTwoFactor)
                await CompleteLoginAsync(result.FullName);
            else if (flow == AuthFlow.Recovery)
            {
                _state.PendingAccessToken = result.AccessToken ?? string.Empty;
                await _navigation.GoToAsync("setnewpassword");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ToggleMode()
    {
        if (!CanUseBackupCode)
            return;

        IsBackupMode = !IsBackupMode;
        IsCodeMode = !IsBackupMode;
        ButtonText = IsBackupMode ? "Verify Backup Code" : "Verify & Continue";
        ToggleModeText = IsBackupMode ? "Use email code instead" : "Use backup code instead";
        ClearError();
        Code = string.Empty;
        BackupCode = string.Empty;
    }

    [RelayCommand]
    private async Task ResendAsync()
    {
        if (!CanResend || IsBusy)
            return;

        ClearError();
        Notice = string.Empty;

        AuthResult result;
        switch (_state.Flow)
        {
            case AuthFlow.Signup:
                result = await _auth.ResendSignupCodeAsync(_state.PendingEmail);
                break;
            case AuthFlow.LoginTwoFactor:
                result = await _auth.SendLoginCodeAsync(_state.PendingEmail);
                break;
            case AuthFlow.Recovery:
                result = await _auth.SendRecoveryCodeAsync(_state.PendingEmail);
                break;
            default:
                result = AuthResult.Fail(AuthErrorKind.Unknown, SupabaseAuthService.GenericErrorMessage);
                break;
        }

        if (!result.IsSuccess)
        {
            ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.GenericErrorMessage;
            RequestShake();
            return;
        }

        Notice = $"A new code was sent to {_state.PendingEmail}.";
        StartResendCountdown();
    }

    [RelayCommand]
    private Task GoBackAsync() => _navigation.GoBackAsync();

    private async Task FinishSignupAsync(AuthResult result)
    {
        var backupCode = BackupCodeGenerator.Generate();
        var displayName = !string.IsNullOrWhiteSpace(result.FullName) ? result.FullName! : _state.PendingName;
        var userId = result.UserId ?? _state.PendingUserId;
        var accessToken = result.AccessToken ?? string.Empty;

        _state.BackupCode = backupCode;
        _state.DisplayName = displayName;
        _state.BackupSaveError = string.Empty;

        var saved = await _profile.SaveBackupCodeAsync(
            userId, _state.PendingEmail, displayName, accessToken, BackupCodeGenerator.Hash(backupCode));

        _state.BackupSaved = saved.Ok;
        if (!saved.Ok)
            _state.BackupSaveError = saved.Error ?? string.Empty;

        await _navigation.GoToAsync("accountcreated");
    }

    private async Task VerifyBackupAsync()
    {
        if (!BackupCodeGenerator.IsCorrectFormat(BackupCode))
        {
            ErrorMessage = "Enter your 8-character backup code.";
            RequestShake();
            return;
        }

        IsBusy = true;
        try
        {
            var check = await _profile.VerifyBackupCodeAsync(
                _state.PendingUserId, _state.PendingAccessToken, BackupCode);

            if (!check.Ok)
            {
                ErrorMessage = check.Error ?? "Incorrect backup code.";
                RequestShake();
                return;
            }

            await CompleteLoginAsync(_state.PendingName);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CompleteLoginAsync(string? fullName)
    {
        var name = !string.IsNullOrWhiteSpace(fullName) ? fullName! : _state.PendingName;
        if (string.IsNullOrWhiteSpace(name))
            name = _state.PendingEmail.Split('@')[0];

        var first = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "there";

        _state.DisplayName = first;
        _settings.DisplayName = first;
        _state.ClearPending();

        await _navigation.GoToAsync("//home");
    }

    private void StartResendCountdown()
    {
        _resendCts?.Cancel();
        var cts = new CancellationTokenSource();
        _resendCts = cts;
        _ = RunResendCountdownAsync(cts.Token);
    }

    private async Task RunResendCountdownAsync(CancellationToken ct)
    {
        var end = DateTimeOffset.UtcNow.AddSeconds(ResendSeconds);
        while (!ct.IsCancellationRequested)
        {
            var remaining = (int)Math.Ceiling((end - DateTimeOffset.UtcNow).TotalSeconds);
            if (remaining <= 0)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    CanResend = true;
                    ResendText = "Resend code";
                });
                return;
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                CanResend = false;
                ResendText = $"Resend code ({remaining}s)";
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
}
