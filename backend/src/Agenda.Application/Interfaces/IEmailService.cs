namespace Agenda.Application.Interfaces;

public interface IEmailService
{
    Task SendPasswordResetAsync(string toEmail, string toName, string resetLink, CancellationToken cancellationToken = default);
}
