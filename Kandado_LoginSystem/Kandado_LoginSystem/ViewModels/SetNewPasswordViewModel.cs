using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class SetNewPasswordViewModel : BaseViewModel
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
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordIcon))]
    private bool _isPasswordHidden = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConfirmPasswordIcon))]
    private bool _isConfirmPasswordHidden = true;

    public string PasswordIcon => IsPasswordHidden ? "icon_eye_off.png" : "icon_eye.png";
    public string ConfirmPasswordIcon => IsConfirmPasswordHidden ? "icon_eye_off.png" : "icon_eye.png";

    [ObservableProperty]
    private string _strengthLabel = "Weak";

    [ObservableProperty]
    private Color _strengthColor = WeakColor;

    [ObservableProperty]
    private double _strengthProgress = 0.1;

    public SetNewPasswordViewModel(IAuthService auth, INavigationService navigation, AppState state)
    {
        _auth = auth;
        _navigation = navigation;
        _state = state;
    }

    public void OnAppearing()
    {
        ClearError();
        Password = string.Empty;
        ConfirmPassword = string.Empty;
        UpdatePasswordState(string.Empty);
    }

    partial void OnPasswordChanged(string value) => UpdatePasswordState(value);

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
    private async Task UpdatePasswordAsync()
    {
        if (IsBusy)
            return;

        ClearError();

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

        IsBusy = true;
        try
        {
            var result = await _auth.UpdatePasswordAsync(_state.PendingAccessToken, Password);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.GenericErrorMessage;
                RequestShake();
                return;
            }

            _state.ClearPending();
            await _navigation.GoToAsync("resetdone");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task GoBackAsync() => _navigation.GoBackAsync();
}
