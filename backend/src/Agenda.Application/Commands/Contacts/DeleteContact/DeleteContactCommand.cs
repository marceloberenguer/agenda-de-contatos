using MediatR;

namespace Agenda.Application.Commands.Contacts.DeleteContact;

public record DeleteContactCommand(Guid Id) : IRequest;
