using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
