using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Kandado_LoginSystem.Models;
using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

/// <summary>
/// Supabase Auth (GoTrue) client over HTTPS REST. Uses only the publishable key.
/// </summary>
public sealed class SupabaseAuthService : IAuthService
{
    public const string NetworkErrorMessage = "No internet connection. Check your connection and try again.";
    public const string InvalidCredentialsMessage = "Incorrect email or password.";
    public const string InvalidCodeMessage = "That code is not valid or has expired. Check the code and try again.";
    public const string GenericErrorMessage = "Something went wrong. Please try again.";
    public const string LocalTestAccessToken = "local-test-session";
    private const string TestUserId = "local-test-user";
    private const string TestAdminId = "local-test-admin";

    private readonly HttpClient _http;
    private readonly INetworkService _network;
    private readonly string _baseUrl = LocalSecrets.SupabaseUrl.TrimEnd('/');
    private readonly string _key = LocalSecrets.SupabasePublishableKey;

    public SupabaseAuthService(HttpClient http, INetworkService network)
    {
        _http = http;
        _network = network;
    }

    public Task<AuthResult> SignUpAsync(string email, string password, string fullName, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (LocalSecrets.EnableTestMode)
            {
                if (IsAdminEmail(cleanEmail))
                    return AuthResult.Fail(AuthErrorKind.AlreadyRegistered,
                        "This email is already registered. Try logging in.");

                if (IsAllowedTestEmail(cleanEmail))
                    return AuthResult.Ok(userId: TestUserId, email: cleanEmail, fullName: fullName.Trim());
            }

            var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/signup",
                new { email = cleanEmail, password, data = new { full_name = fullName.Trim() } }, null, ct);

            if (status is >= 200 and < 300 && doc is not null)
            {
                var root = doc.RootElement;
                var user = root.TryGetProperty("user", out var u) ? u : root;

                // Supabase hides existing confirmed users with an empty identities array.
                if (user.TryGetProperty("identities", out var ids) &&
                    ids.ValueKind == JsonValueKind.Array && ids.GetArrayLength() == 0)
                {
                    return AuthResult.Fail(AuthErrorKind.AlreadyRegistered,
                        "This email is already registered. Try logging in.");
                }

                var id = user.TryGetProperty("id", out var idEl) ? idEl.GetString() : null;
                return AuthResult.Ok(userId: id, email: email.Trim(), fullName: fullName.Trim());
            }

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    public Task<AuthResult> ResendSignupCodeAsync(string email, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (IsLocalTestAccount(cleanEmail))
                return AuthResult.Ok(email: cleanEmail);

            var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/resend",
                new { type = "signup", email = cleanEmail }, null, ct);

            if (status is >= 200 and < 300)
                return AuthResult.Ok(email: email.Trim());

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    public Task<AuthResult> VerifySignupAsync(string email, string code, CancellationToken ct = default)
        => RunAsync(() =>
        {
            var cleanEmail = email.Trim();
            if (IsAllowedTestEmail(cleanEmail))
                return Task.FromResult(VerifyTestCode(cleanEmail, code, TestUserId, "Ken Everard"));

            return VerifyAsync("signup", cleanEmail, code, ct);
        });

    public Task<AuthResult> SignInAsync(string email, string password, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (LocalSecrets.EnableTestMode)
            {
                if (IsAdminEmail(cleanEmail))
                {
                    return string.Equals(password, LocalSecrets.TestAdminPassword, StringComparison.Ordinal)
                        ? AuthResult.Ok(userId: TestAdminId, accessToken: LocalTestAccessToken, email: cleanEmail, fullName: "Admin")
                        : AuthResult.Fail(AuthErrorKind.InvalidCredentials, InvalidCredentialsMessage);
                }

                if (IsAllowedTestEmail(cleanEmail))
                    return AuthResult.Ok(userId: TestUserId, accessToken: LocalTestAccessToken, email: cleanEmail, fullName: "Ken Everard");
            }

            var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/token?grant_type=password",
                new { email = cleanEmail, password }, null, ct);

            if (status is >= 200 and < 300 && doc is not null)
                return ParseSession(doc, email.Trim());

            var text = raw.ToLowerInvariant();
            if (text.Contains("invalid login credentials") || text.Contains("invalid_grant"))
                return AuthResult.Fail(AuthErrorKind.InvalidCredentials, InvalidCredentialsMessage);

            if (text.Contains("email not confirmed"))
                return AuthResult.Fail(AuthErrorKind.NotConfirmed,
                    "Your email is not confirmed. Create the account again and verify your code.");

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    public Task<AuthResult> SendLoginCodeAsync(string email, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (IsLocalTestAccount(cleanEmail))
                return AuthResult.Ok(email: cleanEmail);

            var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/otp",
                new { email = cleanEmail, create_user = false }, null, ct);

            if (status is >= 200 and < 300)
                return AuthResult.Ok(email: email.Trim());

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    public Task<AuthResult> VerifyLoginCodeAsync(string email, string code, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (IsLocalTestAccount(cleanEmail))
            {
                var admin = IsAdminEmail(cleanEmail);
                return VerifyTestCode(cleanEmail, code,
                    admin ? TestAdminId : TestUserId,
                    admin ? "Admin" : "Ken Everard");
            }

            var result = await VerifyAsync("email", cleanEmail, code, ct);
            if (result.IsSuccess)
                return result;

            // Some Supabase projects classify email OTP as "magiclink".
            if (result.ErrorKind == AuthErrorKind.InvalidCode)
                result = await VerifyAsync("magiclink", cleanEmail, code, ct);

            return result;
        });

    public Task<AuthResult> SendRecoveryCodeAsync(string email, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            var cleanEmail = email.Trim();
            if (IsLocalTestAccount(cleanEmail))
                return AuthResult.Ok(email: cleanEmail);

            var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/recover",
                new { email = cleanEmail }, null, ct);

            if (status is >= 200 and < 300)
                return AuthResult.Ok(email: email.Trim());

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    public Task<AuthResult> VerifyRecoveryCodeAsync(string email, string code, CancellationToken ct = default)
        => RunAsync(() =>
        {
            var cleanEmail = email.Trim();
            if (IsLocalTestAccount(cleanEmail))
            {
                var admin = IsAdminEmail(cleanEmail);
                return Task.FromResult(VerifyTestCode(cleanEmail, code,
                    admin ? TestAdminId : TestUserId,
                    admin ? "Admin" : "Ken Everard"));
            }

            return VerifyAsync("recovery", cleanEmail, code, ct);
        });

    public Task<AuthResult> UpdatePasswordAsync(string accessToken, string newPassword, CancellationToken ct = default)
        => RunAsync(async () =>
        {
            if (LocalSecrets.EnableTestMode && accessToken == LocalTestAccessToken)
                return AuthResult.Ok();

            using var request = CreateRequest(HttpMethod.Put, "/auth/v1/user", new { password = newPassword }, accessToken);
            var (status, doc, raw) = await SendRequestAsync(request, ct);

            if (status is >= 200 and < 300)
                return AuthResult.Ok();

            if (raw.Contains("should be different", StringComparison.OrdinalIgnoreCase))
                return AuthResult.Fail(AuthErrorKind.Unknown, "The new password must be different from the old password.");

            return MapError(status, doc, raw, AuthErrorKind.Unknown);
        });

    // ---------- local test mode helpers ----------

    public static bool IsLocalTestAccount(string? email)
        => LocalSecrets.EnableTestMode && (IsAdminEmail(email) || IsAllowedTestEmail(email));

    private static bool IsAdminEmail(string? email)
        => string.Equals((email ?? string.Empty).Trim(), LocalSecrets.TestAdminEmail, StringComparison.OrdinalIgnoreCase);

    private static bool IsAllowedTestEmail(string? email)
        => LocalSecrets.EnableTestMode && string.Equals((email ?? string.Empty).Trim(), LocalSecrets.TestAllowedEmail, StringComparison.OrdinalIgnoreCase);

    private static AuthResult VerifyTestCode(string email, string code, string userId, string fullName)
        => string.Equals(code.Trim(), LocalSecrets.TestCode, StringComparison.Ordinal)
            ? AuthResult.Ok(userId: userId, accessToken: LocalTestAccessToken, email: email, fullName: fullName)
            : AuthResult.Fail(AuthErrorKind.InvalidCode, InvalidCodeMessage);

    // ---------- helpers ----------

    private async Task<AuthResult> VerifyAsync(string type, string email, string code, CancellationToken ct)
    {
        var (status, doc, raw) = await SendAsync(HttpMethod.Post, "/auth/v1/verify",
            new { type, email = email.Trim(), token = code.Trim() }, null, ct);

        if (status is >= 200 and < 300 && doc is not null)
            return ParseSession(doc, email.Trim());

        var text = raw.ToLowerInvariant();
        if (text.Contains("expired") || text.Contains("invalid") || text.Contains("token"))
            return AuthResult.Fail(AuthErrorKind.InvalidCode, InvalidCodeMessage);

        return MapError(status, doc, raw, AuthErrorKind.InvalidCode);
    }

    private static AuthResult ParseSession(JsonDocument doc, string fallbackEmail)
    {
        var root = doc.RootElement;
        var token = root.TryGetProperty("access_token", out var t) ? t.GetString() : null;
        string? userId = null;
        string? email = fallbackEmail;
        string? fullName = null;

        if (root.TryGetProperty("user", out var user) && user.ValueKind == JsonValueKind.Object)
        {
            if (user.TryGetProperty("id", out var id)) userId = id.GetString();
            if (user.TryGetProperty("email", out var e) && e.ValueKind == JsonValueKind.String) email = e.GetString();
            if (user.TryGetProperty("user_metadata", out var meta) && meta.ValueKind == JsonValueKind.Object &&
                meta.TryGetProperty("full_name", out var fn) && fn.ValueKind == JsonValueKind.String)
            {
                fullName = fn.GetString();
            }
        }

        return AuthResult.Ok(userId, token, email, fullName);
    }

    private static AuthResult MapError(int status, JsonDocument? doc, string raw, AuthErrorKind fallbackKind)
    {
        if (status == 429)
            return AuthResult.Fail(AuthErrorKind.RateLimited, "Too many requests. Please wait a minute and try again.");

        if (status == 0)
            return AuthResult.Fail(AuthErrorKind.Network, NetworkErrorMessage);

        if (status >= 500)
            return AuthResult.Fail(AuthErrorKind.Unknown, "The server could not send the email code. Please try again in a moment.");

        var text = raw.ToLowerInvariant();
                    if (text.Contains("invalid login credentials"))
                return AuthResult.Fail(AuthErrorKind.InvalidCredentials, InvalidCredentialsMessage);

            if (text.Contains("security purposes") || text.Contains("only request this after"))
                return AuthResult.Fail(AuthErrorKind.RateLimited, "Please wait a few seconds before you try again.");

        if (text.Contains("invalid") && text.Contains("token"))
            return AuthResult.Fail(AuthErrorKind.InvalidCode, InvalidCodeMessage);

        var message = ExtractMessage(doc);
        if (!string.IsNullOrWhiteSpace(message))
        {
            if (status is 400 or 401 or 403 or 422)
                return AuthResult.Fail(fallbackKind == AuthErrorKind.Unknown ? AuthErrorKind.Unknown : fallbackKind, message);

            return AuthResult.Fail(AuthErrorKind.Unknown, message);
        }

        return AuthResult.Fail(fallbackKind, GenericErrorMessage);
    }

    private static string? ExtractMessage(JsonDocument? doc)
    {
        if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var name in new[] { "error_description", "msg", "message", "error" })
        {
            if (doc.RootElement.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String)
            {
                var value = el.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }
        }

        return null;
    }

    private async Task<AuthResult> RunAsync(Func<Task<AuthResult>> action)
    {
        if (!_network.IsInternetAvailable)
            return AuthResult.Fail(AuthErrorKind.Network, NetworkErrorMessage);

        try
        {
            return await action();
        }
        catch (Exception ex) when (ex is TaskCanceledException or TimeoutException)
        {
            return AuthResult.Fail(AuthErrorKind.Network, "The server took too long to respond. Please try again.");
        }
        catch (Exception ex) when (IsNetworkException(ex))
        {
            return AuthResult.Fail(AuthErrorKind.Network, NetworkErrorMessage);
        }
        catch (Exception)
        {
            return AuthResult.Fail(AuthErrorKind.Unknown, GenericErrorMessage);
        }
    }

    private static bool IsNetworkException(Exception ex)
        => ex is HttpRequestException or TaskCanceledException or TimeoutException or IOException
            || ex.InnerException is System.Net.Sockets.SocketException;

    private HttpRequestMessage CreateRequest(HttpMethod method, string path, object? body, string? bearer)
    {
        var request = new HttpRequestMessage(method, _baseUrl + path);
        request.Headers.TryAddWithoutValidation("apikey", _key);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", string.IsNullOrEmpty(bearer) ? _key : bearer);

        if (body is not null)
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        return request;
    }

    private async Task<(int Status, JsonDocument? Doc, string Raw)> SendAsync(
        HttpMethod method, string path, object? body, string? bearer, CancellationToken ct)
    {
        using var request = CreateRequest(method, path, body, bearer);
        return await SendRequestAsync(request, ct);
    }

    private async Task<(int Status, JsonDocument? Doc, string Raw)> SendRequestAsync(HttpRequestMessage request, CancellationToken ct)
    {
        using var response = await _http.SendAsync(request, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);
        JsonDocument? doc = null;

        if (!string.IsNullOrWhiteSpace(raw))
        {
            try { doc = JsonDocument.Parse(raw); }
            catch (JsonException) { /* not JSON */ }
        }

        return ((int)response.StatusCode, doc, raw);
    }
}
