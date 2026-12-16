using CommunityToolkit.Mvvm.ComponentModel;
using Kandado_LoginSystem.Helpers;

namespace Kandado_LoginSystem.ViewModels;

public abstract partial class BaseViewModel : ObservableObject, IShakeSource
{
    public event EventHandler? ShakeRequested;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = string.Empty;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    partial void OnIsBusyChanged(bool value) => OnBusyChanged(value);

    protected virtual void OnBusyChanged(bool value) { }

    protected void RequestShake() => ShakeRequested?.Invoke(this, EventArgs.Empty);

    protected void ClearError() => ErrorMessage = string.Empty;
}
