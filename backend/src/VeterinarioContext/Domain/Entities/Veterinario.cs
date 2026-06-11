using VetBook.SharedKernel.Entities;
using VetBook.SharedKernel.Exceptions;
using VetBook.SharedKernel.ValueObjects;

namespace VetBook.VeterinarioContext.Domain.Entities;

public class Veterinario : BaseEntity
{
    public string Nome         { get; private set; } = default!;

    public string Crmv         { get; private set; } = default!;

    public string Especialidade { get; private set; } = default!;

    public string EmailValor   { get; private set; } = default!;

    public string Telefone     { get; private set; } = default!;

    public bool   Ativo        { get; private set; }

    public Guid?  ClinicaId    { get; private set; }

    public Clinica? Clinica { get; private set; }

    protected Veterinario() { }

    private Veterinario(string nome, string crmv, string especialidade,
                        Email email, string telefone, Guid? clinicaId)
    {
        Nome         = nome;
        Crmv         = crmv;
        Especialidade = especialidade;
        EmailValor   = email.Valor;
        Telefone     = telefone;
        Ativo        = true; // Todo veterinário começa ativo por padrão
        ClinicaId    = clinicaId;
    }

    public static Veterinario Criar(string nome, string crmv, string especialidade,
                                    string email, string telefone, Guid? clinicaId = null)
    {
        ValidarNome(nome);
        ValidarCrmv(crmv);
        ValidarEspecialidade(especialidade);
        ValidarTelefone(telefone);

        var emailVo = Email.Criar(email);
        return new Veterinario(nome, crmv.ToUpper().Trim(), especialidade, emailVo, telefone, clinicaId);
    }

    public void Atualizar(string nome, string especialidade, string email, string telefone, Guid? clinicaId)
    {
        ValidarNome(nome);
        ValidarEspecialidade(especialidade);
        ValidarTelefone(telefone);

        Nome         = nome;
        Especialidade = especialidade;
        EmailValor   = Email.Criar(email).Valor;
        Telefone     = telefone;
        ClinicaId    = clinicaId;
        SetUpdatedAt();
    }

    public void Ativar()   { Ativo = true;  SetUpdatedAt(); }

    public void Inativar() { Ativo = false; SetUpdatedAt(); }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do veterinario e obrigatorio.");
        if (nome.Length < 3 || nome.Length > 150)
            throw new DomainException("Nome deve ter entre 3 e 150 caracteres.");
    }

    private static void ValidarCrmv(string crmv)
    {
        if (string.IsNullOrWhiteSpace(crmv))
            throw new DomainException("CRMV e obrigatorio.");
        if (crmv.Length < 5 || crmv.Length > 20)
            throw new DomainException("CRMV invalido. Informe no formato UF-XXXXX (ex: SP-12345).");
    }

    private static void ValidarEspecialidade(string especialidade)
    {
        if (string.IsNullOrWhiteSpace(especialidade))
            throw new DomainException("Especialidade e obrigatoria.");
    }

    private static void ValidarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("Telefone e obrigatorio.");
        var digits = new string(telefone.Where(char.IsDigit).ToArray());
        if (digits.Length < 10 || digits.Length > 11)
            throw new DomainException("Telefone invalido.");
    }
}
