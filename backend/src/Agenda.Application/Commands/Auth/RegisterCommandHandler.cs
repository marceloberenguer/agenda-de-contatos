using Agenda.Application.DTOs;
using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new BusinessException("E-mail já está em uso.", "email");

        if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
            throw new BusinessException("Username já está em uso.", "username");

        var hash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Username, request.Email, hash);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Username, user.Email, expiresAt);
    }
}
