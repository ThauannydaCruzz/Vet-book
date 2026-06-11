using Microsoft.EntityFrameworkCore;
using VetBook.AgendamentoContext.Domain.Entities;

namespace VetBook.AgendamentoContext.Infrastructure.Data;

public class AgendamentoDbContext : DbContext
{
    public AgendamentoDbContext(DbContextOptions<AgendamentoDbContext> options) : base(options) { }

    public DbSet<Consulta> Consultas { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgendamentoDbContext).Assembly);
    }
}
