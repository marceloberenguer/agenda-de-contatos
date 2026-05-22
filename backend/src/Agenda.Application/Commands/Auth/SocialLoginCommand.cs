using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public record SocialLoginCommand(string Provider, string Token) : IRequest<AuthResponseDto>;
