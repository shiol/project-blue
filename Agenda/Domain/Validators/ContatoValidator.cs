using Agenda.Domain.Commands;
using FluentValidation;

namespace Agenda.Domain.Validators;

public class ContatoValidator : AbstractValidator<CreateContatoCommand>
{
    public ContatoValidator()
    {
        RuleFor(c => c.Nome).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Telefone).NotEmpty().Matches(@"^\+?\d{8,15}$");
    }
}
