using VetBook.CadastroContext.Application.Interfaces;
using VetBook.CadastroContext.Domain.Interfaces;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.CadastroContext.Application.UseCases.Donos;

public class RemoverDonoUseCase
{
    private readonly IDonoRepository _repository;
    private readonly ICadastroUnitOfWork _unitOfWork;

    public RemoverDonoUseCase(IDonoRepository repository, ICadastroUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var dono = await _repository.ObterComPetsAsync(id, ct)
            ?? throw new NotFoundException("Dono", id);

        if (dono.Pets.Any())
            throw new DomainException("Nao e possivel remover um dono que possui pets cadastrados.");

        _repository.Remover(dono);
        await _unitOfWork.CommitAsync(ct);
    }
}
