using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Commands.Auth;

public record RegisterCommand(string Username, string Email, string Password) : IRequest<AuthResponseDto>;
