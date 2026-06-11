using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetBook.CadastroContext.Domain.Entities;

namespace VetBook.CadastroContext.Infrastructure.Configurations;

public class DonoConfiguration : IEntityTypeConfiguration<Dono>
{
    public void Configure(EntityTypeBuilder<Dono> builder)
    {
        builder.ToTable("Donos");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Nome).IsRequired().HasMaxLength(150);

        builder.Property(d => d.CpfValor)
            .HasColumnName("Cpf").IsRequired().HasMaxLength(11);
        builder.HasIndex(d => d.CpfValor).IsUnique().HasDatabaseName("IX_Donos_Cpf");

        builder.Property(d => d.EmailValor)
            .HasColumnName("Email").IsRequired().HasMaxLength(200);

        builder.Property(d => d.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(d => d.Endereco).IsRequired().HasMaxLength(300);
        builder.Property(d => d.SenhaHash).IsRequired().HasMaxLength(100);
        builder.Property(d => d.DataCadastro).IsRequired();

        builder.HasMany(d => d.Pets)
            .WithOne(p => p.Dono)
            .HasForeignKey(p => p.DonoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
