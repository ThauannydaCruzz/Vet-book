using System.Text.RegularExpressions;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.SharedKernel.ValueObjects;

public sealed class Email : IEquatable<Email>
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Valor { get; }

    private Email(string valor) => Valor = valor.ToLowerInvariant();

    public static Email Criar(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("E-mail não pode ser vazio.");
        if (!EmailRegex.IsMatch(email))
            throw new DomainException("E-mail inválido.");
        return new Email(email);
    }

    public bool Equals(Email? other) => other is not null && Valor == other.Valor;
    public override bool Equals(object? obj) => obj is Email e && Equals(e);
    public override int GetHashCode() => Valor.GetHashCode();
    public override string ToString() => Valor;
}
