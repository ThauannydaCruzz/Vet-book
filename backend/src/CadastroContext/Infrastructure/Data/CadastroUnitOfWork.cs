using VetBook.CadastroContext.Application.Interfaces;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.CadastroContext.Infrastructure.Data;

public class CadastroUnitOfWork : ICadastroUnitOfWork
{
    private readonly CadastroDbContext _context;
    private bool _disposed;

    public CadastroUnitOfWork(CadastroDbContext context) => _context = context;

    public async Task<int> CommitAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose()
    {
        if (!_disposed) { _context.Dispose(); _disposed = true; }
    }
}
