using FluentValidation;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.SharedKernel.ValueObjects;

namespace VetBook.CadastroContext.Application.Validators;

public class CreateDonoValidator : AbstractValidator<CreateDonoRequest>
{
    public CreateDonoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .Length(3, 150).WithMessage("Nome deve ter entre 3 e 150 caracteres.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório.")
            .Must(cpf => Cpf.Validar(cpf)).WithMessage("CPF inválido.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(x => x.Telefone)
            .NotEmpty().WithMessage("Telefone é obrigatório.")
            .Must(tel => new string(tel.Where(char.IsDigit).ToArray()).Length is >= 10 and <= 11)
            .WithMessage("Telefone inválido. Informe DDD + número (10 ou 11 dígitos).");

        RuleFor(x => x.Endereco)
            .NotEmpty().WithMessage("Endereço é obrigatório.")
            .MaximumLength(300).WithMessage("Endereço muito longo.");
    }
}

public class UpdateDonoValidator : AbstractValidator<UpdateDonoRequest>
{
    public UpdateDonoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .Length(3, 150).WithMessage("Nome deve ter entre 3 e 150 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(x => x.Telefone)
            .NotEmpty().WithMessage("Telefone é obrigatório.")
            .Must(tel => new string(tel.Where(char.IsDigit).ToArray()).Length is >= 10 and <= 11)
            .WithMessage("Telefone inválido.");

        RuleFor(x => x.Endereco)
            .NotEmpty().WithMessage("Endereço é obrigatório.")
            .MaximumLength(300).WithMessage("Endereço muito longo.");
    }
}
