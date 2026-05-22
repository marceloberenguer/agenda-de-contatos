using Agenda.Application.Commands.Contacts.UpdateContact;
using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using AutoMapper;
using FluentAssertions;
using Moq;
using Xunit;

namespace Agenda.Tests.Unit.Handlers;

public class UpdateContactCommandHandlerTests
{
    private readonly Mock<IContactRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IMessagePublisher> _publisherMock = new();
    private readonly IMapper _mapper;
    private readonly UpdateContactCommandHandler _sut;

    public UpdateContactCommandHandlerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.CreateMap<Contact, ContactDto>());
        _mapper = config.CreateMapper();
        _sut = new UpdateContactCommandHandler(_repoMock.Object, _uowMock.Object, _publisherMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidUpdate_ReturnsUpdatedDto()
    {
        var id = Guid.NewGuid();
        var contact = new Contact("Old Name", "+55 11 91111-1111", null);
        var command = new UpdateContactCommand(id, "New Name", "+55 11 92222-2222", "new@email.com");

        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(contact);
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, id, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(command.Phone, id, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByEmailAsync(command.Email!, id, default)).ReturnsAsync(false);

        var result = await _sut.Handle(command, default);

        result.Name.Should().Be("New Name");
        _repoMock.Verify(r => r.Update(It.IsAny<Contact>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Handle_ContactNotFound_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Contact?)null);

        var command = new UpdateContactCommand(id, "Name", "+55 81 91111-2222", null);
        var act = async () => await _sut.Handle(command, default);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
