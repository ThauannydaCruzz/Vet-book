using VetBook.CadastroContext.Domain.Entities;

namespace VetBook.CadastroContext.Application.DTOs;

public record CreatePetRequest(
    string Nome,
    string Especie,
    string Raca,
    int Idade,
    decimal Peso,
    SexoPet Sexo,
    string? Observacoes,
    Guid DonoId  // ID do dono responsável pelo pet
);

public record UpdatePetRequest(
    string Nome,
    string Especie,
    string Raca,
    int Idade,
    decimal Peso,
    SexoPet Sexo,
    string? Observacoes
);

public record PetResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Especie { get; init; } = string.Empty;
    public string Raca { get; init; } = string.Empty;
    public int Idade { get; init; }
    public decimal Peso { get; init; }

    public string Sexo { get; init; } = string.Empty;
    public string? Observacoes { get; init; }
    public Guid DonoId { get; init; }

    public string? NomeDono { get; init; }
    public DateTime DataCadastro { get; init; }
}
