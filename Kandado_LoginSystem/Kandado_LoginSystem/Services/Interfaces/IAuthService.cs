using Kandado_LoginSystem.Models;

namespace Kandado_LoginSystem.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResult> SignUpAsync(string email, string password, string fullName, CancellationToken ct = default);
    Task<AuthResult> ResendSignupCodeAsync(string email, CancellationToken ct = default);
    Task<AuthResult> VerifySignupAsync(string email, string code, CancellationToken ct = default);
    Task<AuthResult> SignInAsync(string email, string password, CancellationToken ct = default);
    Task<AuthResult> SendLoginCodeAsync(string email, CancellationToken ct = default);
    Task<AuthResult> VerifyLoginCodeAsync(string email, string code, CancellationToken ct = default);
    Task<AuthResult> SendRecoveryCodeAsync(string email, CancellationToken ct = default);
    Task<AuthResult> VerifyRecoveryCodeAsync(string email, string code, CancellationToken ct = default);
    Task<AuthResult> UpdatePasswordAsync(string accessToken, string newPassword, CancellationToken ct = default);
}
