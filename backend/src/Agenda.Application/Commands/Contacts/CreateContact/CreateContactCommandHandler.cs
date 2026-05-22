using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace Agenda.Application.Commands.Contacts.CreateContact;

public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, ContactDto>
{
    private readonly IContactRepository _contactRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagePublisher _publisher;
    private readonly IMapper _mapper;

    public CreateContactCommandHandler(
        IContactRepository contactRepository,
        IUnitOfWork unitOfWork,
        IMessagePublisher publisher,
        IMapper mapper)
    {
        _contactRepository = contactRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
        _mapper = mapper;
    }

    public async Task<ContactDto> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        await ValidateUniquenessAsync(request, cancellationToken);

        var contact = new Contact(request.Name, request.LastName, request.Phone, request.Email);
        await _contactRepository.AddAsync(contact, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { contact.Id, contact.Name, contact.Phone, contact.Email, EventType = "ContactCreated" },
            "contact.created",
            cancellationToken);

        return _mapper.Map<ContactDto>(contact);
    }

    private async Task ValidateUniquenessAsync(CreateContactCommand request, CancellationToken cancellationToken)
    {
        if (await _contactRepository.ExistsByNameAsync(request.Name, request.LastName, null, cancellationToken))
            throw new BusinessException("Nome já está em uso.", "name");

        if (await _contactRepository.ExistsByPhoneAsync(request.Phone, null, cancellationToken))
            throw new BusinessException("Telefone já está em uso.", "phone");

        if (!string.IsNullOrWhiteSpace(request.Email) &&
            await _contactRepository.ExistsByEmailAsync(request.Email, null, cancellationToken))
            throw new BusinessException("E-mail já está em uso.", "email");
    }
}
