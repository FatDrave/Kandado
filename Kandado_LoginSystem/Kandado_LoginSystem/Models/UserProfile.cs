namespace Kandado_LoginSystem.Models;

public sealed class UserProfile
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? BackupCodeHash { get; set; }
}
