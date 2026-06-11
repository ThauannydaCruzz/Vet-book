using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Interfaces;

namespace VetBook.CadastroContext.Application.UseCases.Donos;

public class ValidarCredenciaisDonoUseCase
{
    private readonly IDonoRepository _repository;

    private readonly IMapper _mapper;

    public ValidarCredenciaisDonoUseCase(IDonoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper     = mapper;
    }

    public async Task<DonoResponse?> ExecuteAsync(string cpf, string senha, CancellationToken ct = default)
    {
        var dono = await _repository.ObterPorCpfAsync(cpf, ct);
        if (dono == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(senha, dono.SenhaHash)) return null;

        return _mapper.Map<DonoResponse>(dono);
    }
}
