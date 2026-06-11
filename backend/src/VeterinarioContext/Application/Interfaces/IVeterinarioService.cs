using VetBook.SharedKernel.Common;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.VeterinarioContext.Application.Interfaces;

public interface IVeterinarioService
{
    Task<VeterinarioResponse> CriarAsync(CreateVeterinarioRequest request, CancellationToken ct = default);

    Task<VeterinarioResponse> AtualizarAsync(Guid id, UpdateVeterinarioRequest request, CancellationToken ct = default);

    Task AtivarAsync(Guid id, CancellationToken ct = default);

    Task InativarAsync(Guid id, CancellationToken ct = default);

    Task RemoverAsync(Guid id, CancellationToken ct = default);

    Task<VeterinarioResponse> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<VeterinarioResponse>> ListarAsync(VeterinarioFiltro filtro, CancellationToken ct = default);

    Task<IEnumerable<VeterinarioResponse>> ListarAtivosAsync(CancellationToken ct = default);
}
