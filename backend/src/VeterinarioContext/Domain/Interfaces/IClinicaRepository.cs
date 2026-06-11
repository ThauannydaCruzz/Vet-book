using VetBook.VeterinarioContext.Domain.Entities;
using VetBook.SharedKernel.Common;

namespace VetBook.VeterinarioContext.Domain.Interfaces;

public interface IClinicaRepository
{
    Task<Clinica?> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<Clinica>> ListarAsync(int page, int pageSize, string? busca, CancellationToken ct = default);

    Task<List<Clinica>> ListarAtivasAsync(CancellationToken ct = default);

    Task<bool> NomeExisteAsync(string nome, Guid? ignorarId, CancellationToken ct = default);

    Task AdicionarAsync(Clinica clinica, CancellationToken ct = default);

    Task RemoverAsync(Clinica clinica, CancellationToken ct = default);
}
