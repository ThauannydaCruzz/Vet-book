using VetBook.AgendamentoContext.Domain.Entities;
using VetBook.AgendamentoContext.Domain.Enums;
using VetBook.SharedKernel.Common;
using VetBook.SharedKernel.Interfaces;

namespace VetBook.AgendamentoContext.Domain.Interfaces;

public interface IConsultaRepository : IRepository<Consulta>
{
    Task<bool> ExisteConflitoPorVeterinarioAsync(Guid veterinarioId, DateTime dataConsulta,
        Guid? ignorarId = null, CancellationToken ct = default);

    Task<bool> ExisteConflitoPorPetAsync(Guid petId, DateTime dataConsulta,
        Guid? ignorarId = null, CancellationToken ct = default);

    Task<IEnumerable<Consulta>> ObterPorPetAsync(Guid petId, CancellationToken ct = default);

    Task<IEnumerable<Consulta>> ObterPorVeterinarioAsync(Guid veterinarioId, CancellationToken ct = default);

    Task<PagedResult<Consulta>> ListarAsync(ConsultaFiltro filtro, CancellationToken ct = default);
}

public class ConsultaFiltro : PagedQuery
{
    public Guid? PetId { get; set; }
    public Guid? VeterinarioId { get; set; }
    public Guid? DonoId { get; set; }           // Filtra consultas dos pets de um dono
    public StatusConsulta? Status { get; set; }
    public DateTime? DataInicio { get; set; }   // Intervalo de datas para busca
    public DateTime? DataFim { get; set; }
}
