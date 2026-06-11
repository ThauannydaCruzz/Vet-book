using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.CadastroContext.Application.Interfaces;

public interface IPetService
{
    Task<PetResponse> CriarAsync(CreatePetRequest request, CancellationToken ct = default);

    Task<PetResponse> AtualizarAsync(Guid id, UpdatePetRequest request, CancellationToken ct = default);

    Task RemoverAsync(Guid id, CancellationToken ct = default);

    Task<PetResponse> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<PetResponse>> ListarAsync(PetFiltro filtro, CancellationToken ct = default);

    Task<IEnumerable<PetResponse>> ObterPorDonoAsync(Guid donoId, CancellationToken ct = default);
}
