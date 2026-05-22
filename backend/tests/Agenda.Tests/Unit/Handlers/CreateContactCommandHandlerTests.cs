using Agenda.Application.Commands.Contacts.CreateContact;
using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using Agenda.Domain.Exceptions;
using Agenda.Domain.Interfaces;
using AutoMapper;
using FluentAssertions;
using Moq;
using Xunit;

namespace Agenda.Tests.Unit.Handlers;

public class CreateContactCommandHandlerTests
{
    private readonly Mock<IContactRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IMessagePublisher> _publisherMock = new();
    private readonly IMapper _mapper;
    private readonly CreateContactCommandHandler _sut;

    public CreateContactCommandHandlerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.CreateMap<Contact, ContactDto>());
        _mapper = config.CreateMapper();
        _sut = new CreateContactCommandHandler(_repoMock.Object, _uowMock.Object, _publisherMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsContactDto()
    {
        var command = new CreateContactCommand("João Silva", "+55 81 99999-1234", "joao@email.com");
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(command.Phone, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByEmailAsync(command.Email!, null, default)).ReturnsAsync(false);

        var result = await _sut.Handle(command, default);

        result.Should().NotBeNull();
        result.Name.Should().Be(command.Name);
        result.Phone.Should().Be(command.Phone);
        result.Email.Should().Be(command.Email);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Contact>(), default), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateName_ThrowsBusinessException()
    {
        var command = new CreateContactCommand("João Silva", "+55 81 99999-1234", null);
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, null, default)).ReturnsAsync(true);

        var act = async () => await _sut.Handle(command, default);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Nome já está em uso*");
    }

    [Fact]
    public async Task Handle_DuplicatePhone_ThrowsBusinessException()
    {
        var command = new CreateContactCommand("Maria Lima", "+55 81 99999-1234", null);
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(command.Phone, null, default)).ReturnsAsync(true);

        var act = async () => await _sut.Handle(command, default);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Telefone já está em uso*");
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsBusinessException()
    {
        var command = new CreateContactCommand("Carlos Reis", "+55 81 99998-5678", "carlos@email.com");
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(command.Phone, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByEmailAsync(command.Email!, null, default)).ReturnsAsync(true);

        var act = async () => await _sut.Handle(command, default);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*E-mail já está em uso*");
    }

    [Fact]
    public async Task Handle_NullEmail_DoesNotCheckEmailDuplicate()
    {
        var command = new CreateContactCommand("Ana Souza", "+55 81 97777-0000", null);
        _repoMock.Setup(r => r.ExistsByNameAsync(command.Name, null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(command.Phone, null, default)).ReturnsAsync(false);

        var result = await _sut.Handle(command, default);

        result.Email.Should().BeNull();
        _repoMock.Verify(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<Guid?>(), default), Times.Never);
    }

    [Fact]
    public async Task Handle_ValidCommand_PublishesEvent()
    {
        var command = new CreateContactCommand("Pedro Torres", "+55 81 98888-7777", null);
        _repoMock.Setup(r => r.ExistsByNameAsync(It.IsAny<string>(), null, default)).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByPhoneAsync(It.IsAny<string>(), null, default)).ReturnsAsync(false);

        await _sut.Handle(command, default);

        _publisherMock.Verify(p => p.PublishAsync(
            It.IsAny<object>(), "contact.created", default), Times.Once);
    }
}
