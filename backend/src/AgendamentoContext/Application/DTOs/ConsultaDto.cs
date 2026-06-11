using VetBook.AgendamentoContext.Domain.Enums;

namespace VetBook.AgendamentoContext.Application.DTOs;

public record CreateConsultaRequest(
    Guid PetId,
    Guid VeterinarioId,
    DateTime DataConsulta,
    string MotivoConsulta,
    string? Observacoes
);

public record UpdateConsultaRequest(
    DateTime DataConsulta,
    string MotivoConsulta,
    string? Observacoes
);

public record CancelarConsultaRequest(string? MotivoCancelamento);

public record FinalizarConsultaRequest(string? Observacoes);

public record ConsultaResponse
{
    public Guid Id { get; init; }
    public Guid PetId { get; init; }
    public string? NomePet { get; init; }
    public Guid VeterinarioId { get; init; }
    public string? NomeVeterinario { get; init; }
    public DateTime DataConsulta { get; init; }
    public string MotivoConsulta { get; init; } = string.Empty;
    public string StatusConsulta { get; init; } = string.Empty;
    public string? Observacoes { get; init; }
    public DateTime DataCadastro { get; init; }
}
