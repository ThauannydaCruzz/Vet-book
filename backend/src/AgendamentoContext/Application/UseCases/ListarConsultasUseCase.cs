using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Common;

namespace VetBook.AgendamentoContext.Application.UseCases;

public class ListarConsultasUseCase
{
    private readonly IConsultaRepository _repository;
    private readonly IMapper _mapper;

    public ListarConsultasUseCase(IConsultaRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<PagedResult<ConsultaResponse>> ExecuteAsync(ConsultaFiltro filtro, CancellationToken ct = default)
    {
        var result = await _repository.ListarAsync(filtro, ct);

        return PagedResult<ConsultaResponse>.Create(
            _mapper.Map<IEnumerable<ConsultaResponse>>(result.Items),
            result.TotalItems, filtro.Page, filtro.PageSize);
    }
}
