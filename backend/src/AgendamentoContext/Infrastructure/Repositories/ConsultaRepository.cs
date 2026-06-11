using Microsoft.EntityFrameworkCore;
using VetBook.AgendamentoContext.Domain.Entities;
using VetBook.AgendamentoContext.Domain.Enums;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.AgendamentoContext.Infrastructure.Data;
using VetBook.CadastroContext.Infrastructure.Data;
using VetBook.SharedKernel.Common;

namespace VetBook.AgendamentoContext.Infrastructure.Repositories;

public class ConsultaRepository : IConsultaRepository
{
    private readonly AgendamentoDbContext _context;

    private readonly CadastroDbContext _cadastroContext;

    private static readonly TimeSpan SlotDuracao = TimeSpan.FromMinutes(60);

    public ConsultaRepository(AgendamentoDbContext context, CadastroDbContext cadastroContext)
    {
        _context = context;
        _cadastroContext = cadastroContext;
    }

    public async Task<Consulta?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Consultas.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IEnumerable<Consulta>> ObterTodosAsync(CancellationToken ct = default)
        => await _context.Consultas.OrderByDescending(c => c.DataConsulta).ToListAsync(ct);

    public async Task<bool> ExisteConflitoPorVeterinarioAsync(Guid veterinarioId, DateTime dataConsulta,
        Guid? ignorarId = null, CancellationToken ct = default)
    {
        var inicio = dataConsulta.AddMinutes(-59);
        var fim = dataConsulta.AddMinutes(59);
        var query = _context.Consultas.Where(c =>
            c.VeterinarioId == veterinarioId &&
            c.DataConsulta >= inicio && c.DataConsulta <= fim &&
            c.StatusConsulta != StatusConsulta.Cancelada); // Consultas canceladas não bloqueiam horário

        if (ignorarId.HasValue) query = query.Where(c => c.Id != ignorarId.Value);
        return await query.AnyAsync(ct);
    }

    public async Task<bool> ExisteConflitoPorPetAsync(Guid petId, DateTime dataConsulta,
        Guid? ignorarId = null, CancellationToken ct = default)
    {
        var inicio = dataConsulta.AddMinutes(-59);
        var fim = dataConsulta.AddMinutes(59);
        var query = _context.Consultas.Where(c =>
            c.PetId == petId &&
            c.DataConsulta >= inicio && c.DataConsulta <= fim &&
            c.StatusConsulta != StatusConsulta.Cancelada);

        if (ignorarId.HasValue) query = query.Where(c => c.Id != ignorarId.Value);
        return await query.AnyAsync(ct);
    }

    public async Task<IEnumerable<Consulta>> ObterPorPetAsync(Guid petId, CancellationToken ct = default)
        => await _context.Consultas
            .Where(c => c.PetId == petId)
            .OrderByDescending(c => c.DataConsulta)
            .ToListAsync(ct);

    public async Task<IEnumerable<Consulta>> ObterPorVeterinarioAsync(Guid veterinarioId, CancellationToken ct = default)
        => await _context.Consultas
            .Where(c => c.VeterinarioId == veterinarioId)
            .OrderByDescending(c => c.DataConsulta)
            .ToListAsync(ct);

    public async Task<PagedResult<Consulta>> ListarAsync(ConsultaFiltro filtro, CancellationToken ct = default)
    {
        var query = _context.Consultas.AsQueryable();

        if (filtro.PetId.HasValue)
            query = query.Where(c => c.PetId == filtro.PetId.Value);

        if (filtro.VeterinarioId.HasValue)
            query = query.Where(c => c.VeterinarioId == filtro.VeterinarioId.Value);

        if (filtro.DonoId.HasValue)
        {
            var petIds = await _cadastroContext.Pets
                .Where(p => p.DonoId == filtro.DonoId.Value)
                .Select(p => p.Id)
                .ToListAsync(ct);
            query = query.Where(c => petIds.Contains(c.PetId));
        }

        if (filtro.Status.HasValue)
            query = query.Where(c => c.StatusConsulta == filtro.Status.Value);

        if (filtro.DataInicio.HasValue)
            query = query.Where(c => c.DataConsulta >= filtro.DataInicio.Value);

        if (filtro.DataFim.HasValue)
            query = query.Where(c => c.DataConsulta <= filtro.DataFim.Value);

        var total = await query.CountAsync(ct);

        query = filtro.OrderBy?.ToLower() switch
        {
            "dataconsulta" => filtro.OrderDescending
                ? query.OrderByDescending(c => c.DataConsulta)
                : query.OrderBy(c => c.DataConsulta),
            "status" => filtro.OrderDescending
                ? query.OrderByDescending(c => c.StatusConsulta)
                : query.OrderBy(c => c.StatusConsulta),
            _ => query.OrderByDescending(c => c.DataConsulta)
        };

        var items = await query
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .ToListAsync(ct);

        return PagedResult<Consulta>.Create(items, total, filtro.Page, filtro.PageSize);
    }

    public async Task AdicionarAsync(Consulta entity, CancellationToken ct = default)
        => await _context.Consultas.AddAsync(entity, ct);

    public void Atualizar(Consulta entity) => _context.Consultas.Update(entity);

    public void Remover(Consulta entity) => _context.Consultas.Remove(entity);
}
