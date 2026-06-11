using VetBook.VeterinarioContext.Application.Interfaces;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.VeterinarioContext.Infrastructure.Data;

public class VeterinarioUnitOfWork : IVeterinarioUnitOfWork
{
    private readonly VeterinarioDbContext _context;
    private bool _disposed;

    public VeterinarioUnitOfWork(VeterinarioDbContext context) => _context = context;

    public async Task<int> CommitAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose()
    {
        if (!_disposed) { _context.Dispose(); _disposed = true; }
    }
}
