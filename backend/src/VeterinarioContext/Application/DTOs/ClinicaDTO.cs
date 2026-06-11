namespace VetBook.VeterinarioContext.Application.DTOs;

public record ClinicaResponse(
    Guid    Id,
    string  Nome,
    string  Endereco,
    string  Telefone,
    string? Email,     // E-mail é opcional na clínica
    bool    Ativo,     // Indica se a clínica está ativa e aceita agendamentos
    DateTime DataCadastro
);

public record CreateClinicaRequest(
    string  Nome,
    string  Endereco,
    string  Telefone,
    string? Email  // Opcional
);

public record UpdateClinicaRequest(
    string  Nome,
    string  Endereco,
    string  Telefone,
    string? Email  // Opcional
);
