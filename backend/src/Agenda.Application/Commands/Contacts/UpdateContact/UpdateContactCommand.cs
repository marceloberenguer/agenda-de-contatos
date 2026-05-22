using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Commands.Contacts.UpdateContact;

public record UpdateContactCommand(
    Guid Id,
    string Name,
    string? LastName,
    string Phone,
    string? Email
) : IRequest<ContactDto>;
