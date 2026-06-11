namespace VetBook.VeterinarioContext.Application.DTOs;

public record CreateVeterinarioRequest(
    string  Nome,
    string  Crmv,           // Registro no Conselho Regional de Medicina Veterinária
    string  Especialidade,
    string  Email,
    string  Telefone,
    Guid?   ClinicaId = null  // Vínculo opcional com clínica
);

public record UpdateVeterinarioRequest(
    string  Nome,
    string  Especialidade,
    string  Email,
    string  Telefone,
    Guid?   ClinicaId = null  // Pode alterar a clínica ou desvincular (null)
);

public record VeterinarioResponse
{
    public Guid     Id           { get; init; }
    public string   Nome         { get; init; } = string.Empty;
    public string   Crmv         { get; init; } = string.Empty;
    public string   Especialidade { get; init; } = string.Empty;

    public string   Email        { get; init; } = string.Empty;
    public string   Telefone     { get; init; } = string.Empty;
    public bool     Ativo        { get; init; }
    public Guid?    ClinicaId    { get; init; }

    public string?  ClinicaNome  { get; init; }
    public DateTime DataCadastro { get; init; }
}
