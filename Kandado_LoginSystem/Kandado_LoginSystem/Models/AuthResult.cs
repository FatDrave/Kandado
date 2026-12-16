namespace Kandado_LoginSystem.Models;

public enum AuthErrorKind
{
    None,
    InvalidCredentials,
    InvalidCode,
    AlreadyRegistered,
    NotConfirmed,
    RateLimited,
    Network,
    Unknown
}

public sealed record AuthResult(
    bool IsSuccess,
    AuthErrorKind ErrorKind = AuthErrorKind.None,
    string? ErrorMessage = null,
    string? UserId = null,
    string? AccessToken = null,
    string? Email = null,
    string? FullName = null)
{
    public static AuthResult Ok(string? userId = null, string? accessToken = null, string? email = null, string? fullName = null)
        => new(true, AuthErrorKind.None, null, userId, accessToken, email, fullName);

    public static AuthResult Fail(AuthErrorKind kind, string message)
        => new(false, kind, message);
}
