using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Infrastructure.Configurations;

public class VeterinarioConfiguration : IEntityTypeConfiguration<Veterinario>
{
    public void Configure(EntityTypeBuilder<Veterinario> builder)
    {
        builder.ToTable("Veterinarios");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Nome).IsRequired().HasMaxLength(150);

        builder.Property(v => v.Crmv).IsRequired().HasMaxLength(20);
        builder.HasIndex(v => v.Crmv).IsUnique().HasDatabaseName("IX_Veterinarios_Crmv");

        builder.Property(v => v.Especialidade).IsRequired().HasMaxLength(100);

        builder.Property(v => v.EmailValor).HasColumnName("Email").IsRequired().HasMaxLength(200);
        builder.Property(v => v.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(v => v.Ativo).IsRequired().HasDefaultValue(true);
        builder.Property(v => v.DataCadastro).IsRequired();

        builder.Property(v => v.ClinicaId);

        builder.HasOne(v => v.Clinica)
            .WithMany()
            .HasForeignKey(v => v.ClinicaId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
