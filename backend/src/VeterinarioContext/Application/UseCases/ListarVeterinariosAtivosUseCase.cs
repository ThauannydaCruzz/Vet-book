using AutoMapper;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Domain.Interfaces;

namespace VetBook.VeterinarioContext.Application.UseCases;

public class ListarVeterinariosAtivosUseCase
{
    private readonly IVeterinarioRepository _repository;
    private readonly IMapper _mapper;

    public ListarVeterinariosAtivosUseCase(IVeterinarioRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<IEnumerable<VeterinarioResponse>> ExecuteAsync(CancellationToken ct = default)
    {
        var vets = await _repository.ListarAtivosAsync(ct);
        return _mapper.Map<IEnumerable<VeterinarioResponse>>(vets);
    }
}
