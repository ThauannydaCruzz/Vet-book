using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Entities;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Donos;

public class CriarDonoUseCase
{
    private readonly IDonoRepository _repository;

    private readonly ICadastroUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    public CriarDonoUseCase(IDonoRepository repository, ICadastroUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<DonoResponse> ExecuteAsync(CreateDonoRequest request, CancellationToken ct = default)
    {
        if (await _repository.CpfExisteAsync(request.Cpf, null, ct))
            throw new DomainException($"CPF {request.Cpf} ja esta cadastrado.");

        var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        var dono = Dono.Criar(request.Nome, request.Cpf, request.Email,
                              request.Telefone, request.Endereco, senhaHash);

        await _repository.AdicionarAsync(dono, ct);
        await _unitOfWork.CommitAsync(ct);

        return _mapper.Map<DonoResponse>(dono);
    }
}
