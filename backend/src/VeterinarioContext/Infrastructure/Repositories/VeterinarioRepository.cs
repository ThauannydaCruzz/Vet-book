using Microsoft.EntityFrameworkCore;
using VetBook.SharedKernel.Common;
using VetBook.VeterinarioContext.Domain.Entities;
using VetBook.VeterinarioContext.Domain.Interfaces;
using VetBook.VeterinarioContext.Infrastructure.Data;

namespace VetBook.VeterinarioContext.Infrastructure.Repositories;

public class VeterinarioRepository : IVeterinarioRepository
{
    private readonly VeterinarioDbContext _context;

    public VeterinarioRepository(VeterinarioDbContext context) => _context = context;

    public async Task<Veterinario?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Veterinarios
            .Include(v => v.Clinica)
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<IEnumerable<Veterinario>> ObterTodosAsync(CancellationToken ct = default)
        => await _context.Veterinarios
            .Include(v => v.Clinica)
            .OrderBy(v => v.Nome).ToListAsync(ct);

    public async Task<IEnumerable<Veterinario>> ListarAtivosAsync(CancellationToken ct = default)
        => await _context.Veterinarios
            .Include(v => v.Clinica)
            .Where(v => v.Ativo)
            .OrderBy(v => v.Nome).ToListAsync(ct);

    public async Task<bool> CrmvExisteAsync(string crmv, Guid? ignorarId = null, CancellationToken ct = default)
    {
        var cleaned = crmv.ToUpper().Trim();
        var query = _context.Veterinarios.Where(v => v.Crmv == cleaned);
        if (ignorarId.HasValue) query = query.Where(v => v.Id != ignorarId.Value);
        return await query.AnyAsync(ct);
    }

    public async Task<PagedResult<Veterinario>> ListarAsync(VeterinarioFiltro filtro, CancellationToken ct = default)
    {
        var query = _context.Veterinarios
            .Include(v => v.Clinica)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.Nome))
            query = query.Where(v => v.Nome.Contains(filtro.Nome));
        if (!string.IsNullOrWhiteSpace(filtro.Crmv))
            query = query.Where(v => v.Crmv.Contains(filtro.Crmv.ToUpper()));
        if (!string.IsNullOrWhiteSpace(filtro.Especialidade))
            query = query.Where(v => v.Especialidade.Contains(filtro.Especialidade));
        if (filtro.Ativo.HasValue)
            query = query.Where(v => v.Ativo == filtro.Ativo.Value);

        var total = await query.CountAsync(ct);

        query = filtro.OrderBy?.ToLower() switch
        {
            "especialidade" => filtro.OrderDescending
                ? query.OrderByDescending(v => v.Especialidade) : query.OrderBy(v => v.Especialidade),
            "datacadastro" => filtro.OrderDescending
                ? query.OrderByDescending(v => v.DataCadastro) : query.OrderBy(v => v.DataCadastro),
            _ => query.OrderBy(v => v.Nome)
        };

        var items = await query
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .ToListAsync(ct);

        return PagedResult<Veterinario>.Create(items, total, filtro.Page, filtro.PageSize);
    }

    public async Task AdicionarAsync(Veterinario entity, CancellationToken ct = default)
        => await _context.Veterinarios.AddAsync(entity, ct);

    public void Atualizar(Veterinario entity) => _context.Veterinarios.Update(entity);

    public void Remover(Veterinario entity)   => _context.Veterinarios.Remove(entity);
}
