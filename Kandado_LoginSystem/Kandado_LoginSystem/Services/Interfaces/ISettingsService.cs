namespace Kandado_LoginSystem.Services.Interfaces;

public interface ISettingsService
{
    bool IsFirstRun { get; }
    void SetFirstRunDone();

    bool RememberEmail { get; set; }
    string RememberedEmail { get; set; }

    string Theme { get; }
    void SetTheme(string theme);

    int FailedAttempts { get; set; }
    DateTimeOffset? LockoutUntil { get; set; }

    string DisplayName { get; set; }
}
