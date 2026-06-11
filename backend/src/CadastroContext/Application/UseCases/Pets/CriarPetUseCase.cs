using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Entities;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Pets;

public class CriarPetUseCase
{
    private readonly IPetRepository _repository;
    private readonly IDonoRepository _donoRepository;  // Usado para validar existência do dono
    private readonly ICadastroUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CriarPetUseCase(IPetRepository repository, IDonoRepository donoRepository,
                           ICadastroUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository      = repository;
        _donoRepository  = donoRepository;
        _unitOfWork      = unitOfWork;
        _mapper          = mapper;
    }

    public async Task<PetResponse> ExecuteAsync(CreatePetRequest request, CancellationToken ct = default)
    {
        var dono = await _donoRepository.ObterPorIdAsync(request.DonoId, ct);
        if (dono == null)
            throw new NotFoundException("Dono", request.DonoId);

        var pet = Pet.Criar(request.Nome, request.Especie, request.Raca,
                            request.Idade, request.Peso, request.Sexo,
                            request.Observacoes, request.DonoId);

        await _repository.AdicionarAsync(pet, ct);
        await _unitOfWork.CommitAsync(ct);
        return _mapper.Map<PetResponse>(pet);
    }
}
