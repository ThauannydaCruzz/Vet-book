using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.CadastroContext.Application.Interfaces;

public interface IDonoService
{
    Task<DonoResponse> CriarAsync(CreateDonoRequest request, CancellationToken ct = default);

    Task<DonoResponse> AtualizarAsync(Guid id, UpdateDonoRequest request, CancellationToken ct = default);

    Task RemoverAsync(Guid id, CancellationToken ct = default);

    Task<DonoResponse> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<DonoResponse>> ListarAsync(DonoFiltro filtro, CancellationToken ct = default);

    Task<DonoResponse?> ValidarCredenciaisAsync(string cpf, string senha, CancellationToken ct = default);
}
