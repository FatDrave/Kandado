using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class ForgotPasswordViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;
    private readonly AppState _state;

    [ObservableProperty]
    private string _email = string.Empty;

    public ForgotPasswordViewModel(IAuthService auth, INavigationService navigation, AppState state)
    {
        _auth = auth;
        _navigation = navigation;
        _state = state;
    }

    public void OnAppearing()
    {
        ClearError();
    }

    [RelayCommand]
    private async Task SendCodeAsync()
    {
        if (IsBusy)
            return;

        ClearError();

        var email = Email.Trim();
        if (!PasswordValidator.IsValidEmail(email))
        {
            ErrorMessage = "Enter a valid email address.";
            RequestShake();
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _auth.SendRecoveryCodeAsync(email);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? SupabaseAuthService.GenericErrorMessage;
                RequestShake();
                return;
            }

            _state.ClearPending();
            _state.Flow = AuthFlow.Recovery;
            _state.PendingEmail = email;

            await _navigation.GoToAsync("verifycode");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task GoBackAsync() => _navigation.GoBackAsync();
}
