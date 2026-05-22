using Agenda.Application.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Agenda.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendPasswordResetAsync(string toEmail, string toName, string resetLink, CancellationToken cancellationToken = default)
    {
        var emailSettings = _configuration.GetSection("EmailSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            emailSettings["FromName"] ?? "Agenda de Contatos",
            emailSettings["FromAddress"] ?? "noreply@agenda.com"));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = "Redefinição de senha — Agenda de Contatos";

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = BuildHtmlEmail(toName, resetLink),
            TextBody = $"Olá {toName},\n\nClique no link abaixo para redefinir sua senha (válido por 1 hora):\n\n{resetLink}\n\nSe você não solicitou isso, ignore este e-mail.",
        };
        message.Body = bodyBuilder.ToMessageBody();

        var host = emailSettings["Host"] ?? "mailhog";
        var port = int.Parse(emailSettings["Port"] ?? "1025");
        var username = emailSettings["Username"];
        var password = emailSettings["Password"];
        var enableSsl = bool.TryParse(emailSettings["EnableSsl"], out var ssl) && ssl;

        var socketOptions = enableSsl
            ? MailKit.Security.SecureSocketOptions.StartTls
            : MailKit.Security.SecureSocketOptions.None;

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, socketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            await client.AuthenticateAsync(username, password, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);

        _logger.LogInformation("Password reset email sent to {Email}. Link: {ResetLink}", toEmail, resetLink);
    }

    private static string BuildHtmlEmail(string name, string resetLink) => $"""
        <!DOCTYPE html>
        <html lang="pt-BR">
        <head><meta charset="UTF-8"></head>
        <body style="font-family: Arial, sans-serif; background: #f4f4f4; padding: 20px;">
          <div style="max-width: 500px; margin: 0 auto; background: white; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 8px rgba(0,0,0,0.1);">
            <div style="background: #10b981; padding: 24px; text-align: center;">
              <h1 style="color: white; margin: 0; font-size: 1.5rem;">Agenda de Contatos</h1>
            </div>
            <div style="padding: 32px;">
              <h2 style="color: #1f2937;">Olá, {name}!</h2>
              <p style="color: #4b5563; line-height: 1.6;">
                Recebemos uma solicitação para redefinir a senha da sua conta.
                Clique no botão abaixo para criar uma nova senha.
              </p>
              <div style="text-align: center; margin: 32px 0;">
                <a href="{resetLink}"
                   style="background: #10b981; color: white; padding: 14px 32px; border-radius: 8px;
                          text-decoration: none; font-weight: bold; font-size: 1rem; display: inline-block;">
                  Redefinir minha senha
                </a>
              </div>
              <p style="color: #6b7280; font-size: 0.875rem;">
                Este link expira em <strong>1 hora</strong>.<br>
                Se você não solicitou a redefinição de senha, ignore este e-mail.
              </p>
              <hr style="border: none; border-top: 1px solid #e5e7eb; margin: 24px 0;">
              <p style="color: #9ca3af; font-size: 0.75rem; text-align: center;">
                Ou copie e cole este link no navegador:<br>
                <a href="{resetLink}" style="color: #10b981; word-break: break-all;">{resetLink}</a>
              </p>
            </div>
          </div>
        </body>
        </html>
        """;
}
