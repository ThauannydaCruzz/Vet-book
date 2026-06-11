using VetBook.AgendamentoContext.Application.Interfaces;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.AgendamentoContext.Infrastructure.Data;

public class AgendamentoUnitOfWork : IAgendamentoUnitOfWork
{
    private readonly AgendamentoDbContext _context;
    private bool _disposed;

    public AgendamentoUnitOfWork(AgendamentoDbContext context) => _context = context;

    public async Task<int> CommitAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose()
    {
        if (!_disposed) { _context.Dispose(); _disposed = true; }
    }
}
