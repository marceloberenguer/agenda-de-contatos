using MediatR;

namespace Agenda.Application.Commands.Auth;

public record ForgotPasswordCommand(string Email) : IRequest;
