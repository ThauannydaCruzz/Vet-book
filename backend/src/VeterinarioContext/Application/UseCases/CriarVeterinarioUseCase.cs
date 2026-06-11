using AutoMapper;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Application.Interfaces;
using VetBook.VeterinarioContext.Domain.Entities;
using VetBook.VeterinarioContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.VeterinarioContext.Application.UseCases;

public class CriarVeterinarioUseCase
{
    private readonly IVeterinarioRepository _repository;
    private readonly IClinicaRepository     _clinicaRepo;
    private readonly IVeterinarioUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CriarVeterinarioUseCase(IVeterinarioRepository repository, IClinicaRepository clinicaRepo,
                                   IVeterinarioUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository  = repository;
        _clinicaRepo = clinicaRepo;
        _unitOfWork  = unitOfWork;
        _mapper      = mapper;
    }

    public async Task<VeterinarioResponse> ExecuteAsync(CreateVeterinarioRequest request, CancellationToken ct = default)
    {
        if (await _repository.CrmvExisteAsync(request.Crmv, null, ct))
            throw new DomainException($"CRMV {request.Crmv} ja esta cadastrado.");

        Clinica? clinica = null;
        if (request.ClinicaId.HasValue)
        {
            clinica = await _clinicaRepo.ObterPorIdAsync(request.ClinicaId.Value, ct)
                ?? throw new NotFoundException("Clinica", request.ClinicaId.Value);
        }

        var vet = Veterinario.Criar(request.Nome, request.Crmv, request.Especialidade,
                                    request.Email, request.Telefone, request.ClinicaId);

        await _repository.AdicionarAsync(vet, ct);
        await _unitOfWork.CommitAsync(ct);

        var resp = _mapper.Map<VeterinarioResponse>(vet);
        return resp with { ClinicaId = clinica?.Id, ClinicaNome = clinica?.Nome };
    }
}
