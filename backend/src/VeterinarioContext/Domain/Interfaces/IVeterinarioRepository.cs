using VetBook.SharedKernel.Common;
using VetBook.SharedKernel.Interfaces;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Domain.Interfaces;

public interface IVeterinarioRepository : IRepository<Veterinario>
{
    Task<bool> CrmvExisteAsync(string crmv, Guid? ignorarId = null, CancellationToken ct = default);

    Task<PagedResult<Veterinario>> ListarAsync(VeterinarioFiltro filtro, CancellationToken ct = default);

    Task<IEnumerable<Veterinario>> ListarAtivosAsync(CancellationToken ct = default);
}

public class VeterinarioFiltro : PagedQuery
{
    public string? Nome { get; set; }
    public string? Crmv { get; set; }
    public string? Especialidade { get; set; }
    public bool? Ativo { get; set; }  // null = todos, true = ativos, false = inativos
}
