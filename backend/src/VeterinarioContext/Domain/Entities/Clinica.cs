namespace VetBook.VeterinarioContext.Domain.Entities;

public class Clinica
{
    public Guid   Id             { get; private set; }
    public string Nome           { get; private set; } = null!;
    public string Endereco       { get; private set; } = null!;
    public string Telefone       { get; private set; } = null!;
    public string? Email         { get; private set; }
    public bool   Ativo          { get; private set; }
    public DateTime DataCadastro { get; private set; }
    public DateTime? DataAtualizacao { get; private set; }

    protected Clinica() { }

    public static Clinica Criar(string nome, string endereco, string telefone, string? email)
    {
        if (string.IsNullOrWhiteSpace(nome))     throw new ArgumentException("Nome e obrigatorio.");
        if (string.IsNullOrWhiteSpace(endereco)) throw new ArgumentException("Endereco e obrigatorio.");
        if (string.IsNullOrWhiteSpace(telefone)) throw new ArgumentException("Telefone e obrigatorio.");

        return new Clinica
        {
            Id           = Guid.NewGuid(),
            Nome         = nome.Trim(),
            Endereco     = endereco.Trim(),
            Telefone     = telefone.Trim(),
            Email        = email?.Trim(),  // Email é opcional — pode ser null
            Ativo        = true,           // Sempre nasce ativa
            DataCadastro = DateTime.UtcNow
        };
    }

    public void Atualizar(string nome, string endereco, string telefone, string? email)
    {
        Nome           = nome.Trim();
        Endereco       = endereco.Trim();
        Telefone       = telefone.Trim();
        Email          = email?.Trim();
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Ativar()   { Ativo = true;  DataAtualizacao = DateTime.UtcNow; }
    public void Inativar() { Ativo = false; DataAtualizacao = DateTime.UtcNow; }
}
