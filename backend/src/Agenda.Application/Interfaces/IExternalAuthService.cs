namespace Agenda.Application.Interfaces;

public record ExternalUserInfo(string Email, string ExternalId, string DisplayName);

public interface IExternalAuthService
{
    Task<ExternalUserInfo> VerifyTokenAsync(string provider, string token, CancellationToken cancellationToken = default);
}
