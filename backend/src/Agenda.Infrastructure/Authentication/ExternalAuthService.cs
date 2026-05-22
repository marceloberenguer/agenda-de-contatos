using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Agenda.Application.Interfaces;
using Agenda.Domain.Exceptions;
using Microsoft.Extensions.Configuration;

namespace Agenda.Infrastructure.Authentication;

public class ExternalAuthService : IExternalAuthService
{
    private readonly HttpClient _http;
    private readonly string? _googleClientId;

    public ExternalAuthService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _googleClientId = configuration["Google:ClientId"];
    }

    public Task<ExternalUserInfo> VerifyTokenAsync(string provider, string token, CancellationToken ct) =>
        provider.ToLowerInvariant() switch
        {
            "google" => VerifyGoogleAsync(token, ct),
            "facebook" => VerifyFacebookAsync(token, ct),
            _ => throw new BusinessException("Provedor não suportado.", "provider"),
        };

    private async Task<ExternalUserInfo> VerifyGoogleAsync(string token, CancellationToken ct)
    {
        var response = await _http.GetAsync(
            $"https://oauth2.googleapis.com/tokeninfo?id_token={token}", ct);

        if (!response.IsSuccessStatusCode)
            throw new BusinessException("Token do Google inválido ou expirado.", "token");

        var info = await response.Content.ReadFromJsonAsync<GoogleTokenInfo>(cancellationToken: ct);

        if (info?.Sub is null)
            throw new BusinessException("Token do Google inválido.", "token");

        if (!string.IsNullOrEmpty(_googleClientId) &&
            !string.Equals(info.Aud, _googleClientId, StringComparison.Ordinal))
            throw new BusinessException("Token do Google não pertence a este app.", "token");

        if (!string.Equals(info.EmailVerified, "true", StringComparison.OrdinalIgnoreCase))
            throw new BusinessException("E-mail do Google não está verificado.", "token");

        if (string.IsNullOrWhiteSpace(info.Email))
            throw new BusinessException("Conta do Google não possui e-mail.", "token");

        return new ExternalUserInfo(info.Email, info.Sub, info.Name ?? info.Email);
    }

    private async Task<ExternalUserInfo> VerifyFacebookAsync(string token, CancellationToken ct)
    {
        var response = await _http.GetAsync(
            $"https://graph.facebook.com/me?fields=id,name,email&access_token={token}", ct);

        if (!response.IsSuccessStatusCode)
            throw new BusinessException("Token do Facebook inválido ou expirado.", "token");

        var info = await response.Content.ReadFromJsonAsync<FacebookUserInfo>(cancellationToken: ct);

        if (info?.Id is null)
            throw new BusinessException("Token do Facebook inválido.", "token");

        if (string.IsNullOrWhiteSpace(info.Email))
            throw new BusinessException("Sua conta do Facebook não tem e-mail público. Adicione um e-mail no Facebook e tente novamente.", "token");

        return new ExternalUserInfo(info.Email, info.Id, info.Name ?? info.Email);
    }

    private sealed record GoogleTokenInfo(
        [property: JsonPropertyName("sub")] string? Sub,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] string? EmailVerified,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("aud")] string? Aud
    );

    private sealed record FacebookUserInfo(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("email")] string? Email
    );
}
