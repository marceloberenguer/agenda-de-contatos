using Agenda.Application.DTOs;
using Agenda.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace Agenda.Application.Queries.Contacts.GetAllContacts;

public class GetAllContactsQueryHandler : IRequestHandler<GetAllContactsQuery, IEnumerable<ContactDto>>
{
    private readonly IContactRepository _contactRepository;
    private readonly IMapper _mapper;

    public GetAllContactsQueryHandler(IContactRepository contactRepository, IMapper mapper)
    {
        _contactRepository = contactRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ContactDto>> Handle(GetAllContactsQuery request, CancellationToken cancellationToken)
    {
        var contacts = await _contactRepository.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.ToLowerInvariant();
            contacts = contacts.Where(c =>
                c.Name.ToLowerInvariant().Contains(term) ||
                (c.LastName != null && c.LastName.ToLowerInvariant().Contains(term)) ||
                c.Phone.Contains(term) ||
                (c.Email != null && c.Email.ToLowerInvariant().Contains(term)));
        }

        return _mapper.Map<IEnumerable<ContactDto>>(contacts);
    }
}
