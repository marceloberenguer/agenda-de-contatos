using MediatR;

namespace Agenda.Application.Commands.Auth;

public record ResetPasswordCommand(string Token, string NewPassword) : IRequest;
