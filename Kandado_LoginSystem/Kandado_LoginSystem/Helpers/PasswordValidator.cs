namespace Kandado_LoginSystem.Helpers;

public sealed record PasswordCheck(bool HasMinLength, bool HasUpper, bool HasLower, bool HasDigit, bool HasSymbol)
{
    public int MetCount => (HasMinLength ? 1 : 0) + (HasUpper ? 1 : 0) + (HasLower ? 1 : 0) + (HasDigit ? 1 : 0) + (HasSymbol ? 1 : 0);
    public bool IsValid => MetCount == 5;

    public string StrengthLabel => MetCount switch
    {
        <= 2 => "Weak",
        3 or 4 => "Fair",
        _ => "Strong"
    };
}

public static class PasswordValidator
{
    public const int MinLength = 8;

    public static PasswordCheck Check(string? password)
    {
        password ??= string.Empty;
        return new PasswordCheck(
            HasMinLength: password.Length >= MinLength,
            HasUpper: password.Any(char.IsUpper),
            HasLower: password.Any(char.IsLower),
            HasDigit: password.Any(char.IsDigit),
            HasSymbol: password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)));
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        email = email.Trim();
        var at = email.IndexOf('@');
        if (at <= 0 || at != email.LastIndexOf('@') || at == email.Length - 1)
            return false;

        var domain = email[(at + 1)..];
        if (domain.Contains("..") || !domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
            return false;

        var dot = domain.LastIndexOf('.');
        return dot > 0 && dot < domain.Length - 1 && email.Length <= 254;
    }
}
