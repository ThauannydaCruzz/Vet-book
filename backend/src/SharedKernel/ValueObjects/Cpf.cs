using VetBook.SharedKernel.Exceptions;

namespace VetBook.SharedKernel.ValueObjects;

public sealed class Cpf : IEquatable<Cpf>
{
    public string Valor { get; }

    private Cpf(string valor) => Valor = valor;

    public static Cpf Criar(string cpf)
    {
        var cleaned = new string(cpf.Where(char.IsDigit).ToArray());
        if (!Validar(cleaned))
            throw new DomainException("CPF inválido.");
        return new Cpf(cleaned);
    }

    public static bool Validar(string cpf)
    {
        var digits = new string(cpf.Where(char.IsDigit).ToArray());
        if (digits.Length != 11) return false;
        if (digits.Distinct().Count() == 1) return false;  // Ex: 111.111.111-11 é inválido

        var sum = 0;
        for (var i = 0; i < 9; i++) sum += int.Parse(digits[i].ToString()) * (10 - i);
        var remainder = (sum * 10) % 11;
        if (remainder == 10 || remainder == 11) remainder = 0;
        if (remainder != int.Parse(digits[9].ToString())) return false;

        sum = 0;
        for (var i = 0; i < 10; i++) sum += int.Parse(digits[i].ToString()) * (11 - i);
        remainder = (sum * 10) % 11;
        if (remainder == 10 || remainder == 11) remainder = 0;
        return remainder == int.Parse(digits[10].ToString());
    }

    public string Formatado()
        => $"{Valor[..3]}.{Valor[3..6]}.{Valor[6..9]}-{Valor[9..11]}";

    public bool Equals(Cpf? other) => other is not null && Valor == other.Valor;
    public override bool Equals(object? obj) => obj is Cpf cpf && Equals(cpf);
    public override int GetHashCode() => Valor.GetHashCode();

    public override string ToString() => Valor;
}
