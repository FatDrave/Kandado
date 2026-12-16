using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.ViewModels;

public partial class AccountCreatedViewModel : BaseViewModel
{
    private readonly AppState _state;
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private string _backupCode = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private bool _showBackupWarning;

    [ObservableProperty]
    private string _backupWarning = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCopiedMessage))]
    private string _copiedMessage = string.Empty;

    public bool HasCopiedMessage => !string.IsNullOrEmpty(CopiedMessage);

    public AccountCreatedViewModel(AppState state, INavigationService navigation)
    {
        _state = state;
        _navigation = navigation;
    }

    public void OnAppearing()
    {
        ClearError();
        CopiedMessage = string.Empty;
        BackupCode = _state.BackupCode;
        Email = _state.PendingEmail;
        ShowBackupWarning = !_state.BackupSaved;
        BackupWarning = _state.BackupSaved
            ? string.Empty
            : $"Your backup code could not be saved to your profile. {_state.BackupSaveError}";
    }

    [RelayCommand]
    private async Task CopyCodeAsync()
    {
        if (string.IsNullOrEmpty(BackupCode))
            return;

        await Clipboard.Default.SetTextAsync(BackupCode);
        CopiedMessage = "Backup code copied.";
    }

    [RelayCommand]
    private async Task ContinueAsync()
    {
        await _navigation.GoToAsync("//home");
    }
}
