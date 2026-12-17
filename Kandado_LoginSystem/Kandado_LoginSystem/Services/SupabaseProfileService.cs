using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Kandado_LoginSystem.Helpers;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

/// <summary>
/// Stores and checks the backup code in the Supabase "profiles" table via REST.
/// Row Level Security lets a user read and write only their own row.
/// </summary>
public sealed class SupabaseProfileService : IProfileService
{
    private const string GenericErrorMessage = "Something went wrong. Please try again.";
    private const string NetworkErrorMessage = SupabaseAuthService.NetworkErrorMessage;

    private readonly HttpClient _http;
    private readonly INetworkService _network;
    private readonly string _baseUrl = LocalSecrets.SupabaseUrl.TrimEnd('/');
    private readonly string _key = LocalSecrets.SupabasePublishableKey;
    private static readonly Dictionary<string, string> LocalBackupHashes = new();

    public SupabaseProfileService(HttpClient http, INetworkService network)
    {
        _http = http;
        _network = network;
    }

    public async Task<ProfileResult> SaveBackupCodeAsync(
        string userId, string email, string? fullName, string accessToken, string backupCodeHash, CancellationToken ct = default)
    {
        if (accessToken == SupabaseAuthService.LocalTestAccessToken)
        {
            LocalBackupHashes[userId] = backupCodeHash;
            return new ProfileResult(true);
        }

        if (!_network.IsInternetAvailable)
            return new ProfileResult(false, NetworkErrorMessage);

        try
        {
            var body = new
            {
                id = userId,
                email,
                full_name = string.IsNullOrWhiteSpace(fullName) ? null : fullName,
                backup_code_hash = backupCodeHash
            };

            using var request = CreateRequest(HttpMethod.Post, "/rest/v1/profiles?on_conflict=id", accessToken, ct);
            request.Headers.TryAddWithoutValidation("Prefer", "resolution=merge-duplicates,return=minimal");
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using var response = await _http.SendAsync(request, ct);
            if (response.IsSuccessStatusCode)
                return new ProfileResult(true);

            var raw = await response.Content.ReadAsStringAsync(ct);
            return new ProfileResult(false, "Could not save the backup code. " + ExtractMessage(raw));
        }
        catch (Exception ex) when (IsNetworkException(ex))
        {
            return new ProfileResult(false, NetworkErrorMessage);
        }
        catch (Exception)
        {
            return new ProfileResult(false, GenericErrorMessage);
        }
    }

    public async Task<ProfileResult> VerifyBackupCodeAsync(
        string userId, string accessToken, string backupCode, CancellationToken ct = default)
    {
        if (accessToken == SupabaseAuthService.LocalTestAccessToken)
        {
            if (!LocalBackupHashes.TryGetValue(userId, out var localHash) || string.IsNullOrEmpty(localHash))
                return new ProfileResult(false, "No backup code found for this account.");

            return string.Equals(localHash, BackupCodeGenerator.Hash(backupCode), StringComparison.OrdinalIgnoreCase)
                ? new ProfileResult(true)
                : new ProfileResult(false, "Incorrect backup code.");
        }

        if (!_network.IsInternetAvailable)
            return new ProfileResult(false, NetworkErrorMessage);

        try
        {
            using var request = CreateRequest(HttpMethod.Get,
                $"/rest/v1/profiles?id=eq.{Uri.EscapeDataString(userId)}&select=backup_code_hash", accessToken, ct);

            using var response = await _http.SendAsync(request, ct);
            var raw = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
                return new ProfileResult(false, ExtractMessage(raw));

            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                return new ProfileResult(false, "No backup code found for this account.");

            var stored = doc.RootElement[0].TryGetProperty("backup_code_hash", out var hashEl) && hashEl.ValueKind == JsonValueKind.String
                ? hashEl.GetString()
                : null;

            if (string.IsNullOrEmpty(stored))
                return new ProfileResult(false, "No backup code found for this account.");

            var matches = string.Equals(stored, BackupCodeGenerator.Hash(backupCode), StringComparison.OrdinalIgnoreCase);
            return matches ? new ProfileResult(true) : new ProfileResult(false, "Incorrect backup code.");
        }
        catch (Exception ex) when (IsNetworkException(ex))
        {
            return new ProfileResult(false, NetworkErrorMessage);
        }
        catch (Exception)
        {
            return new ProfileResult(false, GenericErrorMessage);
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string path, string accessToken, CancellationToken ct)
    {
        var request = new HttpRequestMessage(method, _baseUrl + path);
        request.Headers.TryAddWithoutValidation("apikey", _key);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return request;
    }

    private static string ExtractMessage(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return GenericErrorMessage;

        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                if (doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                {
                    var msg = m.GetString();
                    if (!string.IsNullOrWhiteSpace(msg))
                    {
                        // Table missing in Supabase.
                        if (msg.Contains("Could not find the table", StringComparison.OrdinalIgnoreCase))
                            return "The profiles table is not set up yet. Run supabase/profiles.sql in Supabase.";
                        return msg;
                    }
                }
            }
        }
        catch (JsonException)
        {
            // ignore
        }

        return GenericErrorMessage;
    }

    private static bool IsNetworkException(Exception ex)
        => ex is HttpRequestException or TaskCanceledException or TimeoutException or IOException
            || ex.InnerException is System.Net.Sockets.SocketException;
}
