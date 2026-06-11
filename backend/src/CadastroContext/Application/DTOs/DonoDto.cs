namespace VetBook.CadastroContext.Application.DTOs;

public record CreateDonoRequest(
    string Nome,
    string Cpf,
    string Email,
    string Telefone,
    string Endereco,
    string Senha
);

public record UpdateDonoRequest(
    string Nome,
    string Email,
    string Telefone,
    string Endereco
);

public record DonoResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;

    public string Cpf { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Telefone { get; init; } = string.Empty;
    public string Endereco { get; init; } = string.Empty;
    public DateTime DataCadastro { get; init; }

    public IEnumerable<PetResumoResponse> Pets { get; init; } = [];
}

public record PetResumoResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Especie { get; init; } = string.Empty;
    public string Raca { get; init; } = string.Empty;
}
