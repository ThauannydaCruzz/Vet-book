using VetBook.SharedKernel.Entities;
using VetBook.SharedKernel.Exceptions;
using VetBook.SharedKernel.ValueObjects;

namespace VetBook.CadastroContext.Domain.Entities;

public class Dono : BaseEntity
{
    public string Nome { get; private set; } = default!;

    public string CpfValor { get; private set; } = default!;

    public string EmailValor { get; private set; } = default!;

    public string Telefone { get; private set; } = default!;

    public string Endereco { get; private set; } = default!;

    public string SenhaHash { get; private set; } = default!;

    private readonly List<Pet> _pets = new();

    public IReadOnlyCollection<Pet> Pets => _pets.AsReadOnly();

    protected Dono() { }

    private Dono(string nome, Cpf cpf, Email email, string telefone, string endereco, string senhaHash)
    {
        Nome = nome;
        CpfValor = cpf.Valor;
        EmailValor = email.Valor;
        Telefone = telefone;
        Endereco = endereco;
        SenhaHash = senhaHash;
    }

    public static Dono Criar(string nome, string cpf, string email, string telefone, string endereco, string senhaHash)
    {
        ValidarNome(nome);
        ValidarTelefone(telefone);
        ValidarEndereco(endereco);
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("Senha e obrigatoria.");

        var cpfVo = Cpf.Criar(cpf);
        var emailVo = Email.Criar(email);

        return new Dono(nome, cpfVo, emailVo, telefone, endereco, senhaHash);
    }

    public void Atualizar(string nome, string email, string telefone, string endereco)
    {
        ValidarNome(nome);
        ValidarTelefone(telefone);
        ValidarEndereco(endereco);

        Nome = nome;
        EmailValor = Email.Criar(email).Valor;
        Telefone = telefone;
        Endereco = endereco;
        SetUpdatedAt(); // Registra a data de atualização na BaseEntity
    }

    public void AlterarSenha(string novaSenhaHash)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaHash))
            throw new DomainException("Nova senha invalida.");
        SenhaHash = novaSenhaHash;
        SetUpdatedAt();
    }

    public void AdicionarPet(Pet pet)
    {
        if (pet == null) throw new DomainException("Pet invalido.");
        _pets.Add(pet);
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do dono e obrigatorio.");
        if (nome.Length < 3 || nome.Length > 150)
            throw new DomainException("Nome deve ter entre 3 e 150 caracteres.");
    }

    private static void ValidarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new DomainException("Telefone e obrigatorio.");
        var digits = new string(telefone.Where(char.IsDigit).ToArray());
        if (digits.Length < 10 || digits.Length > 11)
            throw new DomainException("Telefone invalido. Informe DDD + numero.");
    }

    private static void ValidarEndereco(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
            throw new DomainException("Endereco e obrigatorio.");
    }
}
