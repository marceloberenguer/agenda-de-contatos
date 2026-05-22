using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using MediatR;

namespace Agenda.Application.Commands.Contacts.DeleteContact;

public class DeleteContactCommandHandler : IRequestHandler<DeleteContactCommand>
{
    private readonly IContactRepository _contactRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagePublisher _publisher;

    public DeleteContactCommandHandler(
        IContactRepository contactRepository,
        IUnitOfWork unitOfWork,
        IMessagePublisher publisher)
    {
        _contactRepository = contactRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task Handle(DeleteContactCommand request, CancellationToken cancellationToken)
    {
        var contact = await _contactRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contact), request.Id);

        contact.SoftDelete();
        _contactRepository.Update(contact);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(
            new { contact.Id, EventType = "ContactDeleted" },
            "contact.deleted",
            cancellationToken);
    }
}
