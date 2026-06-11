using Microsoft.EntityFrameworkCore;
using VetBook.CadastroContext.Domain.Entities;

namespace VetBook.CadastroContext.Infrastructure.Data;

public class CadastroDbContext : DbContext
{
    public CadastroDbContext(DbContextOptions<CadastroDbContext> options) : base(options) { }

    public DbSet<Dono> Donos { get; set; } = default!;

    public DbSet<Pet> Pets { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CadastroDbContext).Assembly);
    }
}
