using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Infrastructure.Configurations;

public class ClinicaConfiguration : IEntityTypeConfiguration<Clinica>
{
    public void Configure(EntityTypeBuilder<Clinica> builder)
    {
        builder.ToTable("Clinicas");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Endereco).IsRequired().HasMaxLength(400);
        builder.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Email).HasMaxLength(200);  // Opcional — sem IsRequired

        builder.Property(c => c.Ativo).IsRequired().HasDefaultValue(true);
        builder.Property(c => c.DataCadastro).IsRequired();

        builder.HasIndex(c => c.Nome).IsUnique().HasDatabaseName("IX_Clinicas_Nome");
    }
}
