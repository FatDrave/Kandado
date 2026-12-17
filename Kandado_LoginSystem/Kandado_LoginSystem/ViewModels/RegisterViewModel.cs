using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private static readonly Color WeakColor = Color.FromArgb("#DC2626");
    private static readonly Color FairColor = Color.FromArgb("#D97706");
    private static readonly Color StrongColor = Color.FromArgb("#16A34A");

    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;
    private readonly AppState _state;

    public ObservableCollection<PasswordRule> Rules { get; } = new()
    {
        new PasswordRule("At least 8 characters"),
        new PasswordRule("One uppercase letter"),
        new PasswordRule("One lowercase letter"),
        new PasswordRule("One number"),
        new PasswordRule("One special character")
    };

    [ObservableProperty]
    private string _fullName = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private bool _acceptTerms;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordIcon))]
    private bool _isPasswordHidden = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConfirmPasswordIcon))]
    private bool _isConfirmPasswordHidden = true;

    public string PasswordIcon => IsPasswordHidden ? "icon_eye_off.png" : "icon_eye.png";
    public string ConfirmPasswordIcon => IsConfirmPasswordHidden ? "icon_eye_off.png" : "icon_eye.png";

    [ObservableProperty]
    private double _pageProgress;

    [ObservableProperty]
    private string _progressHint = string.Empty;

    private bool _transitioning;

    [ObservableProperty]
    private string _strengthLabel = "Weak";

    [ObservableProperty]
    private Color _strengthColor = WeakColor;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StrengthBarWidth))]
    private double _strengthProgress = 0.1;

    public double StrengthBarWidth => StrengthProgress;

    public RegisterViewModel(IAuthService auth, INavigationService navigation, AppState state)
    {
        _auth = auth;
        _navigation = navigation;
        _state = state;
        UpdateProgress();
    }

    public void OnAppearing()
    {
        _state.ClearPending();
        ClearError();
    }

    partial void OnPasswordChanged(string value)
    {
        UpdatePasswordState(value);
        UpdateProgress();
    }

    partial void OnFullNameChanged(string value) => UpdateProgress();
    partial void OnEmailChanged(string value) => UpdateProgress();
    partial void OnConfirmPasswordChanged(string value) => UpdateProgress();
    partial void OnAcceptTermsChanged(bool value) => UpdateProgress();

    private void UpdateProgress()
    {
        var done = 0;

        if ((FullName ?? string.Empty).Trim().Length >= 3)
            done++;
        if (PasswordValidator.IsValidEmail(Email))
            done++;
        if (PasswordValidator.Check(Password).IsValid)
            done++;
        if (!string.IsNullOrEmpty(ConfirmPassword) &&
            string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
            done++;
        if (AcceptTerms)
            done++;

        var percent = done * 20;
        PageProgress = percent / 100.0;
        ProgressHint = $"{GetProgressMessage(done)} · {percent}%";
    }

    private static string GetProgressMessage(int done) => done switch
    {
        0 => "Fill in the form to create your account",
        1 => "Nice start",
        2 => "Looking good",
        3 => "Halfway there",
        4 => "Almost done",
        _ => "You're all set"
    };

    private void UpdatePasswordState(string? value)
    {
        var check = PasswordValidator.Check(value);

        Rules[0].IsMet = check.HasMinLength;
        Rules[1].IsMet = check.HasUpper;
        Rules[2].IsMet = check.HasLower;
        Rules[3].IsMet = check.HasDigit;
        Rules[4].IsMet = check.HasSymbol;

        StrengthLabel = check.StrengthLabel;
        StrengthColor = check.MetCount switch
        {
            <= 2 => WeakColor,
            3 or 4 => FairColor,
            _ => StrongColor
        };
        StrengthProgress = Math.Max(0.1, check.MetCount / 5.0);
    }

    [RelayCommand]
    private void TogglePassword() => IsPasswordHidden = !IsPasswordHidden;

    [RelayCommand]
    private void ToggleConfirmPassword() => IsConfirmPasswordHidden = !IsConfirmPasswordHidden;

    [RelayCommand]
    private Task GoToTermsAsync() => _navigation.GoToAsync("terms");

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        if (_transitioning)
            return;

        _transitioning = true;
        try
        {
            await RequestTransitionAsync("down");
            await _navigation.GoToAsync("..", animate: false);
        }
        finally
        {
            _transitioning = false;
        }
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (IsBusy)
            return;

        ClearError();

        var name = FullName.Trim();
        var email = Email.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorMessage = "Enter your full name.";
            RequestShake();
            return;
        }

        if (!PasswordValidator.IsValidEmail(email))
        {
            ErrorMessage = "Enter a valid email address.";
            RequestShake();
            return;
        }

        if (!PasswordValidator.Check(Password).IsValid)
        {
            ErrorMessage = "Your password does not meet all the rules yet.";
            RequestShake();
            return;
        }

        if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "Passwords do not match.";
            RequestShake();
            return;
        }

        if (!AcceptTerms)
        {
            ErrorMessage = "You must accept the Terms and Conditions.";
            RequestShake();
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _auth.SignUpAsync(email, Password, name);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.GenericErrorMessage;
                RequestShake();
                return;
            }

            _state.ClearPending();
            _state.Flow = AuthFlow.Signup;
            _state.PendingEmail = email;
            _state.PendingName = name;
            _state.PendingUserId = result.UserId ?? string.Empty;

            await _navigation.GoToAsync("verifycode");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
