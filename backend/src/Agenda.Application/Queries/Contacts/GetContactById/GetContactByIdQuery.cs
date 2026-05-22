using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Queries.Contacts.GetContactById;

public record GetContactByIdQuery(Guid Id) : IRequest<ContactDto>;
