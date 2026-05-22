using Agenda.Application.DTOs;
using MediatR;

namespace Agenda.Application.Queries.Contacts.GetAllContacts;

public record GetAllContactsQuery(string? Search = null) : IRequest<IEnumerable<ContactDto>>;
