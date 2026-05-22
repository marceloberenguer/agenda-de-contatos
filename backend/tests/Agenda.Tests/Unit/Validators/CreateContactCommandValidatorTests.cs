using Agenda.Application.Commands.Contacts.CreateContact;
using Agenda.Application.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace Agenda.Tests.Unit.Validators;

public class CreateContactCommandValidatorTests
{
    private readonly CreateContactCommandValidator _sut = new();

    [Theory]
    [InlineData("+55 81 99999-8888")]
    [InlineData("+55 11 3333-4444")]
    [InlineData("+1 21 98765-4321")]
    public void Validate_ValidPhone_ShouldPass(string phone)
    {
        var result = _sut.TestValidate(new CreateContactCommand("Nome Teste", phone, null));
        result.ShouldNotHaveValidationErrorFor(x => x.Phone);
    }

    [Theory]
    [InlineData("81 99999-8888")]
    [InlineData("+55 819999-8888")]
    [InlineData("99999-8888")]
    [InlineData("+55 8 99999-8888")]
    [InlineData("")]
    [InlineData("abc")]
    public void Validate_InvalidPhone_ShouldFail(string phone)
    {
        var result = _sut.TestValidate(new CreateContactCommand("Nome Teste", phone, null));
        result.ShouldHaveValidationErrorFor(x => x.Phone);
    }

    [Theory]
    [InlineData("valid@email.com")]
    [InlineData("user.name+tag@example.org")]
    public void Validate_ValidEmail_ShouldPass(string email)
    {
        var result = _sut.TestValidate(new CreateContactCommand("Nome", "+55 81 99999-0000", email));
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    public void Validate_InvalidEmail_ShouldFail(string email)
    {
        var result = _sut.TestValidate(new CreateContactCommand("Nome", "+55 81 99999-0000", email));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_NullEmail_ShouldPass()
    {
        var result = _sut.TestValidate(new CreateContactCommand("Nome", "+55 81 99999-0000", null));
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_EmptyName_ShouldFail()
    {
        var result = _sut.TestValidate(new CreateContactCommand("", "+55 81 99999-0000", null));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameTooLong_ShouldFail()
    {
        var longName = new string('A', 151);
        var result = _sut.TestValidate(new CreateContactCommand(longName, "+55 81 99999-0000", null));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_ValidCommand_ShouldPassAll()
    {
        var result = _sut.TestValidate(new CreateContactCommand("João da Silva", "+55 81 99999-8888", "joao@exemplo.com"));
        result.ShouldNotHaveAnyValidationErrors();
    }
}
