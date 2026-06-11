using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Application.Interfaces;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.AgendamentoContext.Application.UseCases;

public class ConfirmarConsultaUseCase
{
    private readonly IConsultaRepository _repository;
    private readonly IAgendamentoUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ConfirmarConsultaUseCase(IConsultaRepository repository, IAgendamentoUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<ConsultaResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var consulta = await _repository.ObterPorIdAsync(id, ct)
            ?? throw new NotFoundException("Consulta", id);

        consulta.Confirmar();
        _repository.Atualizar(consulta);
        await _unitOfWork.CommitAsync(ct);
        return _mapper.Map<ConsultaResponse>(consulta);
    }
}
