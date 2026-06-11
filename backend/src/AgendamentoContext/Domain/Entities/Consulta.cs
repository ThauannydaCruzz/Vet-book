using VetBook.AgendamentoContext.Domain.Enums;
using VetBook.SharedKernel.Entities;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.AgendamentoContext.Domain.Entities;

public class Consulta : BaseEntity
{
    public Guid PetId { get; private set; }

    public Guid VeterinarioId { get; private set; }

    public DateTime DataConsulta { get; private set; }

    public string MotivoConsulta { get; private set; } = default!;

    public StatusConsulta StatusConsulta { get; private set; }

    public string? Observacoes { get; private set; }

    protected Consulta() { }

    private Consulta(Guid petId, Guid veterinarioId, DateTime dataConsulta,
                     string motivoConsulta, string? observacoes)
    {
        PetId = petId;
        VeterinarioId = veterinarioId;
        DataConsulta = dataConsulta;
        MotivoConsulta = motivoConsulta;
        Observacoes = observacoes;
        StatusConsulta = StatusConsulta.Agendada; // Status inicial sempre é "Agendada"
    }

    public static Consulta Criar(Guid petId, Guid veterinarioId, DateTime dataConsulta,
                                  string motivoConsulta, string? observacoes)
    {
        Validar(petId, veterinarioId, dataConsulta, motivoConsulta);
        return new Consulta(petId, veterinarioId, dataConsulta, motivoConsulta, observacoes);
    }

    public void Confirmar()
    {
        if (StatusConsulta != StatusConsulta.Agendada)
            throw new DomainException("Apenas consultas agendadas podem ser confirmadas.");
        StatusConsulta = StatusConsulta.Confirmada;
        SetUpdatedAt();
    }

    public void Cancelar(string? motivoCancelamento = null)
    {
        if (StatusConsulta == StatusConsulta.Finalizada)
            throw new DomainException("Consulta finalizada nao pode ser cancelada.");
        if (StatusConsulta == StatusConsulta.Cancelada)
            throw new DomainException("Consulta ja esta cancelada.");

        StatusConsulta = StatusConsulta.Cancelada;
        if (motivoCancelamento is not null)
            Observacoes = motivoCancelamento;
        SetUpdatedAt();
    }

    public void Finalizar(string? observacoes = null)
    {
        if (StatusConsulta == StatusConsulta.Cancelada)
            throw new DomainException("Consulta cancelada nao pode ser finalizada.");
        if (StatusConsulta == StatusConsulta.Finalizada)
            throw new DomainException("Consulta ja esta finalizada.");

        StatusConsulta = StatusConsulta.Finalizada;
        if (observacoes is not null)
            Observacoes = observacoes;
        SetUpdatedAt();
    }

    public void Reagendar(DateTime novaData, string motivo)
    {
        if (StatusConsulta is StatusConsulta.Cancelada or StatusConsulta.Finalizada)
            throw new DomainException("Nao e possivel reagendar uma consulta cancelada ou finalizada.");
        if (novaData <= DateTime.UtcNow)
            throw new DomainException("A nova data da consulta deve ser futura.");

        DataConsulta = novaData;
        MotivoConsulta = motivo;
        SetUpdatedAt();
    }

    private static void Validar(Guid petId, Guid veterinarioId, DateTime dataConsulta, string motivo)
    {
        if (petId == Guid.Empty)
            throw new DomainException("Pet e obrigatorio.");
        if (veterinarioId == Guid.Empty)
            throw new DomainException("Veterinario e obrigatorio.");
        if (dataConsulta <= DateTime.UtcNow)
            throw new DomainException("A data da consulta deve ser futura.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new DomainException("Motivo da consulta e obrigatorio.");
        if (motivo.Length > 500)
            throw new DomainException("Motivo deve ter no maximo 500 caracteres.");
    }
}
