using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Application.Interfaces;
using VetBook.AgendamentoContext.Domain.Entities;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.AgendamentoContext.Application.UseCases;

public class AgendarConsultaUseCase
{
    private readonly IConsultaRepository _repository;

    private readonly IAgendamentoUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    public AgendarConsultaUseCase(IConsultaRepository repository, IAgendamentoUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<ConsultaResponse> ExecuteAsync(CreateConsultaRequest request, CancellationToken ct = default)
    {
        if (await _repository.ExisteConflitoPorVeterinarioAsync(request.VeterinarioId, request.DataConsulta, null, ct))
            throw new DomainException("O veterinario ja possui uma consulta agendada neste horario.");

        if (await _repository.ExisteConflitoPorPetAsync(request.PetId, request.DataConsulta, null, ct))
            throw new DomainException("O pet ja possui uma consulta agendada neste horario.");

        var consulta = Consulta.Criar(request.PetId, request.VeterinarioId,
                                      request.DataConsulta, request.MotivoConsulta, request.Observacoes);

        await _repository.AdicionarAsync(consulta, ct);
        await _unitOfWork.CommitAsync(ct);

        return _mapper.Map<ConsultaResponse>(consulta);
    }
}
