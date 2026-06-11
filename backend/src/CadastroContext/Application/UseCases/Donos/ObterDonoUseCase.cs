using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Donos;

public class ObterDonoUseCase
{
    private readonly IDonoRepository _repository;
    private readonly IMapper _mapper;

    public ObterDonoUseCase(IDonoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<DonoResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var dono = await _repository.ObterComPetsAsync(id, ct)
            ?? throw new NotFoundException("Dono", id);
        return _mapper.Map<DonoResponse>(dono);
    }
}
