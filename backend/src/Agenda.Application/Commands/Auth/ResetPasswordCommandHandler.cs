using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public ResetPasswordCommandHandler(
        IPasswordResetTokenRepository tokenRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _tokenRepository = tokenRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var resetToken = await _tokenRepository.GetByTokenAsync(request.Token, cancellationToken)
            ?? throw new BusinessException("Token inválido ou expirado.", "token");

        if (!resetToken.IsValid())
            throw new BusinessException("Token inválido ou expirado.", "token");

        var user = await _userRepository.GetByIdAsync(resetToken.UserId, cancellationToken)
            ?? throw new BusinessException("Usuário não encontrado.", "token");

        user.UpdatePassword(_passwordHasher.Hash(request.NewPassword));
        resetToken.MarkAsUsed();

        _tokenRepository.Update(resetToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
