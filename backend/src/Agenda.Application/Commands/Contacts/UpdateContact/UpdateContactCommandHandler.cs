using Agenda.Application.DTOs;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace Agenda.Application.Commands.Contacts.UpdateContact;

public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand, ContactDto>
{
    private readonly IContactRepository _contactRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagePublisher _publisher;
    private readonly IMapper _mapper;

    public UpdateContactCommandHandler(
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

    public async Task<ContactDto> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
    {
        var contact = await _contactRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contact), request.Id);

        await ValidateUniquenessAsync(request, cancellationToken);

        contact.Update(request.Name, request.LastName, request.Phone, request.Email);
        _contactRepository.Update(contact);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { contact.Id, contact.Name, contact.Phone, contact.Email, EventType = "ContactUpdated" },
            "contact.updated",
            cancellationToken);

        return _mapper.Map<ContactDto>(contact);
    }

    private async Task ValidateUniquenessAsync(UpdateContactCommand request, CancellationToken cancellationToken)
    {
        if (await _contactRepository.ExistsByNameAsync(request.Name, request.LastName, request.Id, cancellationToken))
            throw new BusinessException("Nome já está em uso.", "name");

        if (await _contactRepository.ExistsByPhoneAsync(request.Phone, request.Id, cancellationToken))
            throw new BusinessException("Telefone já está em uso.", "phone");

        if (!string.IsNullOrWhiteSpace(request.Email) &&
            await _contactRepository.ExistsByEmailAsync(request.Email, request.Id, cancellationToken))
            throw new BusinessException("E-mail já está em uso.", "email");
    }
}
