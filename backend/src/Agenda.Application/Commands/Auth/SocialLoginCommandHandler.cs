using System.Text;
using System.Text.RegularExpressions;
using Agenda.Application.DTOs;
using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public class SocialLoginCommandHandler : IRequestHandler<SocialLoginCommand, AuthResponseDto>
{
    private readonly IExternalAuthService _externalAuth;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public SocialLoginCommandHandler(
        IExternalAuthService externalAuth,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtService jwtService)
    {
        _externalAuth = externalAuth;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(SocialLoginCommand request, CancellationToken cancellationToken)
    {
        var info = await _externalAuth.VerifyTokenAsync(request.Provider, request.Token, cancellationToken);

        var user = await _userRepository.GetByExternalIdAsync(request.Provider, info.ExternalId, cancellationToken)
                ?? await _userRepository.GetByEmailAsync(info.Email, cancellationToken);

        if (user is null)
        {
            var username = await GenerateUniqueUsernameAsync(info.DisplayName, info.Email, cancellationToken);
            user = User.CreateFromSocial(username, info.Email, request.Provider, info.ExternalId);
            await _userRepository.AddAsync(user, cancellationToken);
        }
        else if (user.ExternalId is null)
        {
            user.LinkExternal(request.Provider, info.ExternalId);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Username, user.Email, expiresAt);
    }

    private async Task<string> GenerateUniqueUsernameAsync(string displayName, string email, CancellationToken ct)
    {
        // Normalize: remove accents, spaces → dots, keep alphanumeric + dots
        var normalized = displayName
            .Normalize(NormalizationForm.FormD)
            .ToLowerInvariant()
            .Replace(" ", ".");

        normalized = Regex.Replace(normalized, @"[^a-z0-9\.]", "");

        if (string.IsNullOrWhiteSpace(normalized))
            normalized = email.Split('@')[0].ToLowerInvariant();

        if (normalized.Length > 50)
            normalized = normalized[..50];

        var username = normalized;
        var suffix = 2;
        while (await _userRepository.ExistsByUsernameAsync(username, ct))
            username = $"{normalized}{suffix++}";

        return username;
    }
}
