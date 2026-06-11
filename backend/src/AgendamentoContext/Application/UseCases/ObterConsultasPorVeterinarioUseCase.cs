using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Domain.Interfaces;

namespace VetBook.AgendamentoContext.Application.UseCases;

public class ObterConsultasPorVeterinarioUseCase
{
    private readonly IConsultaRepository _repository;
    private readonly IMapper _mapper;

    public ObterConsultasPorVeterinarioUseCase(IConsultaRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<IEnumerable<ConsultaResponse>> ExecuteAsync(Guid veterinarioId, CancellationToken ct = default)
    {
        var consultas = await _repository.ObterPorVeterinarioAsync(veterinarioId, ct);
        return _mapper.Map<IEnumerable<ConsultaResponse>>(consultas);
    }
}
