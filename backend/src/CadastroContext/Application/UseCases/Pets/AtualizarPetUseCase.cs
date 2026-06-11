using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Pets;

public class AtualizarPetUseCase
{
    private readonly IPetRepository _repository;
    private readonly ICadastroUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AtualizarPetUseCase(IPetRepository repository, ICadastroUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<PetResponse> ExecuteAsync(Guid id, UpdatePetRequest request, CancellationToken ct = default)
    {
        var pet = await _repository.ObterPorIdAsync(id, ct)
            ?? throw new NotFoundException("Pet", id);

        pet.Atualizar(request.Nome, request.Especie, request.Raca,
                      request.Idade, request.Peso, request.Sexo, request.Observacoes);
        _repository.Atualizar(pet);
        await _unitOfWork.CommitAsync(ct);
        return _mapper.Map<PetResponse>(pet);
    }
}
