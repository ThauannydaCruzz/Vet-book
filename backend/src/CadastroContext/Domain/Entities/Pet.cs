using VetBook.SharedKernel.Entities;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Domain.Entities;

public enum SexoPet { Macho, Femea }

public class Pet : BaseEntity
{
    public string Nome { get; private set; } = default!;

    public string Especie { get; private set; } = default!;

    public string Raca { get; private set; } = default!;

    public int Idade { get; private set; }

    public decimal Peso { get; private set; }

    public SexoPet Sexo { get; private set; }

    public string? Observacoes { get; private set; }

    public Guid DonoId { get; private set; }

    public Dono? Dono { get; private set; }

    protected Pet() { }

    private Pet(string nome, string especie, string raca, int idade,
                decimal peso, SexoPet sexo, string? observacoes, Guid donoId)
    {
        Nome = nome;
        Especie = especie;
        Raca = raca;
        Idade = idade;
        Peso = peso;
        Sexo = sexo;
        Observacoes = observacoes;
        DonoId = donoId;
    }

    public static Pet Criar(string nome, string especie, string raca, int idade,
                            decimal peso, SexoPet sexo, string? observacoes, Guid donoId)
    {
        Validar(nome, especie, raca, idade, peso, donoId);
        return new Pet(nome, especie, raca, idade, peso, sexo, observacoes, donoId);
    }

    public void Atualizar(string nome, string especie, string raca, int idade,
                          decimal peso, SexoPet sexo, string? observacoes)
    {
        Validar(nome, especie, raca, idade, peso, DonoId);
        Nome = nome;
        Especie = especie;
        Raca = raca;
        Idade = idade;
        Peso = peso;
        Sexo = sexo;
        Observacoes = observacoes;
        SetUpdatedAt();
    }

    private static void Validar(string nome, string especie, string raca,
                                 int idade, decimal peso, Guid donoId)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do pet e obrigatorio.");
        if (nome.Length > 100)
            throw new DomainException("Nome do pet deve ter no maximo 100 caracteres.");
        if (string.IsNullOrWhiteSpace(especie))
            throw new DomainException("Especie e obrigatoria.");
        if (string.IsNullOrWhiteSpace(raca))
            throw new DomainException("Raca e obrigatoria.");
        if (idade < 0 || idade > 50)
            throw new DomainException("Idade invalida para o pet.");
        if (peso <= 0)
            throw new DomainException("Peso deve ser maior que zero.");
        if (donoId == Guid.Empty)
            throw new DomainException("Dono e obrigatorio para cadastro de pet.");
    }
}
