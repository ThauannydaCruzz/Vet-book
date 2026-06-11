namespace VetBook.SharedKernel.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    public DateTime DataCadastro { get; protected set; }

    public DateTime? DataAtualizacao { get; protected set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        DataCadastro = DateTime.UtcNow;
    }

    protected void SetUpdatedAt() => DataAtualizacao = DateTime.UtcNow;

    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity other) return false;
        if (ReferenceEquals(this, other)) return true;  // Mesma referência → igual
        if (GetType() != other.GetType()) return false;  // Tipos diferentes → não igual
        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
        => Equals(left, right);

    public static bool operator !=(BaseEntity? left, BaseEntity? right)
        => !Equals(left, right);
}
