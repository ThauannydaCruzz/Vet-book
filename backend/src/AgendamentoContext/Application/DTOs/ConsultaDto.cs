using VetBook.AgendamentoContext.Domain.Enums;

namespace VetBook.AgendamentoContext.Application.DTOs;

<<<<<<< HEAD
// DTO de entrada para agendar uma nova consulta.
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
public record CreateConsultaRequest(
    Guid PetId,
    Guid VeterinarioId,
    DateTime DataConsulta,
    string MotivoConsulta,
    string? Observacoes
);

<<<<<<< HEAD
// DTO de entrada para reagendar uma consulta existente.
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
public record UpdateConsultaRequest(
    DateTime DataConsulta,
    string MotivoConsulta,
    string? Observacoes
);

public record CancelarConsultaRequest(string? MotivoCancelamento);

public record FinalizarConsultaRequest(string? Observacoes);

<<<<<<< HEAD
// DTO de saída retornado após qualquer operação com consulta.
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
public record ConsultaResponse
{
    public Guid Id { get; init; }
    public Guid PetId { get; init; }

<<<<<<< HEAD
    // Nome do pet — preenchido no use case
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
    public string? NomePet { get; init; }

    public Guid VeterinarioId { get; init; }

<<<<<<< HEAD
    // Nome do veterinário — preenchido no Use Case
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
    public string? NomeVeterinario { get; init; }

    public DateTime DataConsulta { get; init; }
    public string MotivoConsulta { get; init; } = string.Empty;

<<<<<<< HEAD
    // Status agendado ou confirmado
=======
>>>>>>> 762e45d (Atualização do projeto VetBook)
    public string StatusConsulta { get; init; } = string.Empty;

    public string? Observacoes { get; init; }
    public DateTime DataCadastro { get; init; }
}
