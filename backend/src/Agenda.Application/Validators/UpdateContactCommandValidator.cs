using Agenda.Application.Commands.Contacts.UpdateContact;
using FluentValidation;

namespace Agenda.Application.Validators;

public class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    private const string PhonePattern = @"^\+\d{1,3} \d{2} \d{4,5}-\d{4}$";

    public UpdateContactCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id é obrigatório.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.LastName)
            .MaximumLength(150).WithMessage("Sobrenome deve ter no máximo 150 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.LastName));

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefone é obrigatório.")
            .Matches(PhonePattern).WithMessage("Telefone inválido. Use o formato: +55 81 99999-8888 (DDI DDD Número).");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("E-mail inválido.")
            .MaximumLength(254).WithMessage("E-mail deve ter no máximo 254 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
