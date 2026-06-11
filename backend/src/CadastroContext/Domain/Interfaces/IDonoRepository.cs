using VetBook.CadastroContext.Domain.Entities;
using VetBook.SharedKernel.Common;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.CadastroContext.Domain.Interfaces;

public interface IDonoRepository : IRepository<Dono>
{
    Task<bool> CpfExisteAsync(string cpf, Guid? ignorarId = null, CancellationToken ct = default);

    Task<Dono?> ObterComPetsAsync(Guid id, CancellationToken ct = default);

    Task<Dono?> ObterPorCpfAsync(string cpf, CancellationToken ct = default);

    Task<PagedResult<Dono>> ListarAsync(DonoFiltro filtro, CancellationToken ct = default);
}

public class DonoFiltro : PagedQuery
{
    public string? Nome { get; set; }
    public string? Cpf { get; set; }
    public string? Email { get; set; }
}
