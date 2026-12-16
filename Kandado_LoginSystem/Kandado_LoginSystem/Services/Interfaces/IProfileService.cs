namespace Kandado_LoginSystem.Services.Interfaces;

public sealed record ProfileResult(bool Ok, string? Error = null);

public interface IProfileService
{
    Task<ProfileResult> SaveBackupCodeAsync(string userId, string email, string? fullName, string accessToken, string backupCodeHash, CancellationToken ct = default);
    Task<ProfileResult> VerifyBackupCodeAsync(string userId, string accessToken, string backupCode, CancellationToken ct = default);
}
