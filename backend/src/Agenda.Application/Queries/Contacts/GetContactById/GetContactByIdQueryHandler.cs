using Agenda.Application.DTOs;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace Agenda.Application.Queries.Contacts.GetContactById;

public class GetContactByIdQueryHandler : IRequestHandler<GetContactByIdQuery, ContactDto>
{
    private readonly IContactRepository _contactRepository;
    private readonly IMapper _mapper;

    public GetContactByIdQueryHandler(IContactRepository contactRepository, IMapper mapper)
    {
        _contactRepository = contactRepository;
        _mapper = mapper;
    }

    public async Task<ContactDto> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
    {
        var contact = await _contactRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contact), request.Id);

        return _mapper.Map<ContactDto>(contact);
    }
}
