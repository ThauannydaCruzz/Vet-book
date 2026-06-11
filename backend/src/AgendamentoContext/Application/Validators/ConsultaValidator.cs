using FluentValidation;
using VetBook.AgendamentoContext.Application.DTOs;

namespace VetBook.AgendamentoContext.Application.Validators;

public class CreateConsultaValidator : AbstractValidator<CreateConsultaRequest>
{
    public CreateConsultaValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty().WithMessage("Pet é obrigatório.");

        RuleFor(x => x.VeterinarioId)
            .NotEmpty().WithMessage("Veterinário é obrigatório.");

        RuleFor(x => x.DataConsulta)
            .NotEmpty().WithMessage("Data da consulta é obrigatória.")
            .GreaterThan(DateTime.Now).WithMessage("A data da consulta deve ser futura.");

        RuleFor(x => x.MotivoConsulta)
            .NotEmpty().WithMessage("Motivo da consulta é obrigatório.")
            .MaximumLength(500).WithMessage("Motivo deve ter no máximo 500 caracteres.");

        RuleFor(x => x.Observacoes)
            .MaximumLength(500).WithMessage("Observações devem ter no máximo 500 caracteres.")
            .When(x => x.Observacoes is not null);
    }
}

public class UpdateConsultaValidator : AbstractValidator<UpdateConsultaRequest>
{
    public UpdateConsultaValidator()
    {
        RuleFor(x => x.DataConsulta)
            .NotEmpty().WithMessage("Data da consulta é obrigatória.")
            .GreaterThan(DateTime.Now).WithMessage("A data da consulta deve ser futura.");

        RuleFor(x => x.MotivoConsulta)
            .NotEmpty().WithMessage("Motivo da consulta é obrigatório.")
            .MaximumLength(500).WithMessage("Motivo deve ter no máximo 500 caracteres.");
    }
}
