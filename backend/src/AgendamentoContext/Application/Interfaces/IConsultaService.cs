using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.AgendamentoContext.Application.Interfaces;

public interface IConsultaService
{
    Task<ConsultaResponse> AgendarAsync(CreateConsultaRequest request, CancellationToken ct = default);

<<<<<<< HEAD
    // Reagenda uma consulta com nova data/hora
    Task<ConsultaResponse> ReagendarAsync(Guid id, UpdateConsultaRequest request, CancellationToken ct = default);

    // Confirma uma consulta agendada (Agendada ou Confirmada)
    Task<ConsultaResponse> ConfirmarAsync(Guid id, CancellationToken ct = default);

    // Cancela uma consulta 
    Task<ConsultaResponse> CancelarAsync(Guid id, CancelarConsultaRequest request, CancellationToken ct = default);

    // Finaliza uma consulta após o atendimento ( Confirmada → Finalizada)
    Task<ConsultaResponse> FinalizarAsync(Guid id, FinalizarConsultaRequest request, CancellationToken ct = default);

    // Busca uma consulta pelo seu ID 
    Task<ConsultaResponse> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    // Lista consultas com filtro 
=======
    Task<ConsultaResponse> ReagendarAsync(Guid id, UpdateConsultaRequest request, CancellationToken ct = default);

    Task<ConsultaResponse> ConfirmarAsync(Guid id, CancellationToken ct = default);

    Task<ConsultaResponse> CancelarAsync(Guid id, CancelarConsultaRequest request, CancellationToken ct = default);

    Task<ConsultaResponse> FinalizarAsync(Guid id, FinalizarConsultaRequest request, CancellationToken ct = default);

    Task<ConsultaResponse> ObterPorIdAsync(Guid id, CancellationToken ct = default);

>>>>>>> 762e45d (Atualização do projeto VetBook)
    Task<PagedResult<ConsultaResponse>> ListarAsync(ConsultaFiltro filtro, CancellationToken ct = default);

    Task<IEnumerable<ConsultaResponse>> ObterPorPetAsync(Guid petId, CancellationToken ct = default);

    Task<IEnumerable<ConsultaResponse>> ObterPorVeterinarioAsync(Guid veterinarioId, CancellationToken ct = default);
}
