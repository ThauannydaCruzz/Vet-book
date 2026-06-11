using VetBook.CadastroContext.Domain.Entities;
using VetBook.SharedKernel.Common;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.CadastroContext.Domain.Interfaces;

public interface IPetRepository : IRepository<Pet>
{
    Task<IEnumerable<Pet>> ObterPorDonoAsync(Guid donoId, CancellationToken ct = default);

    Task<PagedResult<Pet>> ListarAsync(PetFiltro filtro, CancellationToken ct = default);

    Task<bool> PossuiConsultasFuturasAsync(Guid petId, CancellationToken ct = default);
}

public class PetFiltro : PagedQuery
{
    public string? Nome { get; set; }
    public string? Especie { get; set; }
    public string? Raca { get; set; }
    public Guid? DonoId { get; set; }  // Filtra pets de um dono específico
}
