using System.Globalization;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

public sealed class SettingsService : ISettingsService
{
    private const string KeyFirstRunDone = "first_run_done";
    private const string KeyRememberEmail = "remember_email";
    private const string KeyRememberedEmail = "remembered_email";
    private const string KeyTheme = "theme";
    private const string KeyFailedAttempts = "failed_attempts";
    private const string KeyLockoutUntil = "lockout_until_utc_ticks";
    private const string KeyDisplayName = "display_name";

    public bool IsFirstRun => !Preferences.Default.Get(KeyFirstRunDone, false);

    public void SetFirstRunDone() => Preferences.Default.Set(KeyFirstRunDone, true);

    public bool RememberEmail
    {
        get => Preferences.Default.Get(KeyRememberEmail, false);
        set => Preferences.Default.Set(KeyRememberEmail, value);
    }

    public string RememberedEmail
    {
        get => Preferences.Default.Get(KeyRememberedEmail, string.Empty);
        set => Preferences.Default.Set(KeyRememberedEmail, value ?? string.Empty);
    }

    public string Theme => Preferences.Default.Get(KeyTheme, "light");

    public void SetTheme(string theme) => Preferences.Default.Set(KeyTheme, theme == "dark" ? "dark" : "light");

    public int FailedAttempts
    {
        get => Preferences.Default.Get(KeyFailedAttempts, 0);
        set => Preferences.Default.Set(KeyFailedAttempts, value);
    }

    public DateTimeOffset? LockoutUntil
    {
        get
        {
            var raw = Preferences.Default.Get(KeyLockoutUntil, string.Empty);
            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ticks) && ticks > 0)
                return new DateTimeOffset(ticks, TimeSpan.Zero);
            return null;
        }
        set
        {
            if (value is null)
            {
                Preferences.Default.Remove(KeyLockoutUntil);
                return;
            }

            Preferences.Default.Set(KeyLockoutUntil, value.Value.UtcTicks.ToString(CultureInfo.InvariantCulture));
        }
    }

    public string DisplayName
    {
        get => Preferences.Default.Get(KeyDisplayName, string.Empty);
        set => Preferences.Default.Set(KeyDisplayName, value ?? string.Empty);
    }
}
