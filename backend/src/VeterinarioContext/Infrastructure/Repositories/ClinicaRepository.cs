using Microsoft.EntityFrameworkCore;
using VetBook.SharedKernel.Common;
using VetBook.VeterinarioContext.Domain.Entities;
using VetBook.VeterinarioContext.Domain.Interfaces;
using VetBook.VeterinarioContext.Infrastructure.Data;

namespace VetBook.VeterinarioContext.Infrastructure.Repositories;

public class ClinicaRepository : IClinicaRepository
{
    private readonly VeterinarioDbContext _db;
    public ClinicaRepository(VeterinarioDbContext db) => _db = db;

    public Task<Clinica?> ObterPorIdAsync(Guid id, CancellationToken ct)
        => _db.Clinicas.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<PagedResult<Clinica>> ListarAsync(
        int page, int pageSize, string? busca, CancellationToken ct)
    {
        var query = _db.Clinicas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(c => c.Nome.Contains(busca) || c.Endereco.Contains(busca));

        query = query.OrderBy(c => c.Nome);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return PagedResult<Clinica>.Create(items, total, page, pageSize);
    }

    public Task<List<Clinica>> ListarAtivasAsync(CancellationToken ct)
        => _db.Clinicas.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync(ct);

    public Task<bool> NomeExisteAsync(string nome, Guid? ignorarId, CancellationToken ct)
        => _db.Clinicas.AnyAsync(c => c.Nome == nome && (ignorarId == null || c.Id != ignorarId), ct);

    public async Task AdicionarAsync(Clinica clinica, CancellationToken ct)
        => await _db.Clinicas.AddAsync(clinica, ct);

    public Task RemoverAsync(Clinica clinica, CancellationToken ct)
    {
        _db.Clinicas.Remove(clinica);
        return Task.CompletedTask;
    }
}
