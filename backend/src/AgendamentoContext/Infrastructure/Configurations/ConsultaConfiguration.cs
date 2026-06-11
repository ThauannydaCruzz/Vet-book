using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetBook.AgendamentoContext.Domain.Entities;

namespace VetBook.AgendamentoContext.Infrastructure.Configurations;

public class ConsultaConfiguration : IEntityTypeConfiguration<Consulta>
{
    public void Configure(EntityTypeBuilder<Consulta> builder)
    {
        builder.ToTable("Consultas");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.PetId).IsRequired();
        builder.Property(c => c.VeterinarioId).IsRequired();

        builder.Property(c => c.DataConsulta).IsRequired();

        builder.Property(c => c.MotivoConsulta)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.StatusConsulta)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.Observacoes)
            .HasMaxLength(500);

        builder.Property(c => c.DataCadastro).IsRequired();

        builder.HasIndex(c => c.VeterinarioId)
            .HasDatabaseName("IX_Consultas_VeterinarioId");

        builder.HasIndex(c => c.PetId)
            .HasDatabaseName("IX_Consultas_PetId");

        builder.HasIndex(c => c.DataConsulta)
            .HasDatabaseName("IX_Consultas_DataConsulta");
    }
}
