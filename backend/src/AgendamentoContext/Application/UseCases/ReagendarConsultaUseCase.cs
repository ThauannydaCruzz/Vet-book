using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Application.Interfaces;
using VetBook.AgendamentoContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.AgendamentoContext.Application.UseCases;

public class ReagendarConsultaUseCase
{
    private readonly IConsultaRepository _repository;
    private readonly IAgendamentoUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReagendarConsultaUseCase(IConsultaRepository repository, IAgendamentoUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<ConsultaResponse> ExecuteAsync(Guid id, UpdateConsultaRequest request, CancellationToken ct = default)
    {
        var consulta = await _repository.ObterPorIdAsync(id, ct)
            ?? throw new NotFoundException("Consulta", id);

        if (await _repository.ExisteConflitoPorVeterinarioAsync(consulta.VeterinarioId, request.DataConsulta, id, ct))
            throw new DomainException("O veterinario ja possui uma consulta agendada neste horario.");

        if (await _repository.ExisteConflitoPorPetAsync(consulta.PetId, request.DataConsulta, id, ct))
            throw new DomainException("O pet ja possui uma consulta agendada neste horario.");

        consulta.Reagendar(request.DataConsulta, request.MotivoConsulta);
        _repository.Atualizar(consulta);
        await _unitOfWork.CommitAsync(ct);
        return _mapper.Map<ConsultaResponse>(consulta);
    }
}
