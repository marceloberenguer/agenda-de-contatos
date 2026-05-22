using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Commands.Contacts.CreateContact;

public record CreateContactCommand(
    string Name,
    string? LastName,
    string Phone,
    string? Email
) : IRequest<ContactDto>;
