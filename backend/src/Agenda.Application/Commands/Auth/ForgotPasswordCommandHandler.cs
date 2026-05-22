using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Agenda.Application.Commands.Auth;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Não revelar se o e-mail existe ou não (segurança)
        if (user is null)
        {
            _logger.LogInformation("Forgot password requested for non-existent email: {Email}", request.Email);
            return;
        }

        var resetToken = new PasswordResetToken(user.Id);
        await _tokenRepository.AddAsync(resetToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var frontendUrl = _configuration["App:FrontendUrl"] ?? "http://localhost:8080";
        var resetLink = $"{frontendUrl}/reset-password?token={resetToken.Token}";

        await _emailService.SendPasswordResetAsync(user.Email, user.Username, resetLink, cancellationToken);

        _logger.LogInformation("Password reset email sent to {Email}", user.Email);
    }
}
