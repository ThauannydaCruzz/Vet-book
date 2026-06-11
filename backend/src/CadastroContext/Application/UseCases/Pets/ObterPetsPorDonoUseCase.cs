using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Interfaces;

namespace VetBook.CadastroContext.Application.UseCases.Pets;

public class ObterPetsPorDonoUseCase
{
    private readonly IPetRepository _repository;
    private readonly IMapper _mapper;

    public ObterPetsPorDonoUseCase(IPetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<IEnumerable<PetResponse>> ExecuteAsync(Guid donoId, CancellationToken ct = default)
    {
        var pets = await _repository.ObterPorDonoAsync(donoId, ct);
        return _mapper.Map<IEnumerable<PetResponse>>(pets);
    }
}
