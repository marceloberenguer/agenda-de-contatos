using Agenda.Application.Commands.Contacts.DeleteContact;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace Agenda.Tests.Unit.Handlers;

public class DeleteContactCommandHandlerTests
{
    private readonly Mock<IContactRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IMessagePublisher> _publisherMock = new();
    private readonly DeleteContactCommandHandler _sut;

    public DeleteContactCommandHandlerTests()
    {
        _sut = new DeleteContactCommandHandler(_repoMock.Object, _uowMock.Object, _publisherMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingContact_SoftDeletes()
    {
        var id = Guid.NewGuid();
        var contact = new Contact("Test", "+55 81 99999-0000", null);
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(contact);

        await _sut.Handle(new DeleteContactCommand(id), default);

        contact.IsActive.Should().BeFalse();
        _repoMock.Verify(r => r.Update(contact), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Handle_ContactNotFound_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Contact?)null);

        var act = async () => await _sut.Handle(new DeleteContactCommand(id), default);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_Deletion_PublishesEvent()
    {
        var id = Guid.NewGuid();
        var contact = new Contact("Test", "+55 81 99999-0000", null);
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(contact);

        await _sut.Handle(new DeleteContactCommand(id), default);

        _publisherMock.Verify(p => p.PublishAsync(It.IsAny<object>(), "contact.deleted", default), Times.Once);
    }
}
