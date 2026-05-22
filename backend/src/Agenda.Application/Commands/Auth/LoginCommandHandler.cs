using Agenda.Application.DTOs;
using Agenda.Application.Interfaces;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new BusinessException("Credenciais inválidas.", "email");

        if (string.IsNullOrEmpty(user.PasswordHash) || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new BusinessException("Credenciais inválidas.", "password");

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Username, user.Email, expiresAt);
    }
}
