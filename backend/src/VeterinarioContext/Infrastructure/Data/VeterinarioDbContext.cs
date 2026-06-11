using Microsoft.EntityFrameworkCore;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Infrastructure.Data;

public class VeterinarioDbContext : DbContext
{
    public VeterinarioDbContext(DbContextOptions<VeterinarioDbContext> options) : base(options) { }

    public DbSet<Veterinario> Veterinarios { get; set; } = default!;
    public DbSet<Clinica>     Clinicas     { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VeterinarioDbContext).Assembly);
    }
}
