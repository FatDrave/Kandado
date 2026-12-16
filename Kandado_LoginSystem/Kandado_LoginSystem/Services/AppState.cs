namespace Kandado_LoginSystem.Services;

public enum AuthFlow
{
    None,
    Signup,
    LoginTwoFactor,
    Recovery
}

/// <summary>
/// In-memory state that moves between screens. Nothing here is saved to disk
/// except the display name and remembered email in Preferences.
/// No session is kept after login.
/// </summary>
public sealed class AppState
{
    public AuthFlow Flow { get; set; } = AuthFlow.None;

    public string PendingEmail { get; set; } = string.Empty;
    public string PendingName { get; set; } = string.Empty;
    public string PendingUserId { get; set; } = string.Empty;
    public string PendingAccessToken { get; set; } = string.Empty;

    public string BackupCode { get; set; } = string.Empty;
    public bool BackupSaved { get; set; }
    public string BackupSaveError { get; set; } = string.Empty;

    public string Notice { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    public void ClearPending()
    {
        Flow = AuthFlow.None;
        PendingEmail = string.Empty;
        PendingName = string.Empty;
        PendingUserId = string.Empty;
        PendingAccessToken = string.Empty;
        BackupCode = string.Empty;
        BackupSaved = false;
        BackupSaveError = string.Empty;
        Notice = string.Empty;
    }
}
