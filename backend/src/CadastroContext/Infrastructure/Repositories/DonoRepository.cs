using Microsoft.EntityFrameworkCore;
using VetBook.CadastroContext.Domain.Entities;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.CadastroContext.Infrastructure.Data;
using VetBook.SharedKernel.Common;

namespace VetBook.CadastroContext.Infrastructure.Repositories;

public class DonoRepository : IDonoRepository
{
    private readonly CadastroDbContext _context;

    public DonoRepository(CadastroDbContext context) => _context = context;

    public async Task<Dono?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Donos.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<Dono?> ObterComPetsAsync(Guid id, CancellationToken ct = default)
        => await _context.Donos.Include(d => d.Pets)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<Dono?> ObterPorCpfAsync(string cpf, CancellationToken ct = default)
    {
        var cleaned = new string(cpf.Where(char.IsDigit).ToArray());
        return await _context.Donos.FirstOrDefaultAsync(d => d.CpfValor == cleaned, ct);
    }

    public async Task<IEnumerable<Dono>> ObterTodosAsync(CancellationToken ct = default)
        => await _context.Donos.ToListAsync(ct);

    public async Task<bool> CpfExisteAsync(string cpf, Guid? ignorarId = null, CancellationToken ct = default)
    {
        var cleaned = new string(cpf.Where(char.IsDigit).ToArray());
        var query = _context.Donos.Where(d => d.CpfValor == cleaned);
        if (ignorarId.HasValue) query = query.Where(d => d.Id != ignorarId.Value);
        return await query.AnyAsync(ct);
    }

    public async Task<PagedResult<Dono>> ListarAsync(DonoFiltro filtro, CancellationToken ct = default)
    {
        var query = _context.Donos.Include(d => d.Pets).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.Nome))
            query = query.Where(d => d.Nome.Contains(filtro.Nome));
        if (!string.IsNullOrWhiteSpace(filtro.Cpf))
        {
            var cleaned = new string(filtro.Cpf.Where(char.IsDigit).ToArray());
            query = query.Where(d => d.CpfValor.Contains(cleaned));
        }
        if (!string.IsNullOrWhiteSpace(filtro.Email))
            query = query.Where(d => d.EmailValor.Contains(filtro.Email.ToLower()));

        var total = await query.CountAsync(ct);

        query = filtro.OrderBy?.ToLower() switch
        {
            "nome" => filtro.OrderDescending ? query.OrderByDescending(d => d.Nome) : query.OrderBy(d => d.Nome),
            "datacadastro" => filtro.OrderDescending ? query.OrderByDescending(d => d.DataCadastro) : query.OrderBy(d => d.DataCadastro),
            _ => query.OrderBy(d => d.Nome)
        };

        var items = await query
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .ToListAsync(ct);

        return PagedResult<Dono>.Create(items, total, filtro.Page, filtro.PageSize);
    }

    public async Task AdicionarAsync(Dono entity, CancellationToken ct = default)
        => await _context.Donos.AddAsync(entity, ct);

    public void Atualizar(Dono entity) => _context.Donos.Update(entity);

    public void Remover(Dono entity) => _context.Donos.Remove(entity);
}
