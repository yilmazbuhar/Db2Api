using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application;

public record DeleteProductCommand(Guid id) : IRequest;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IRdbmsDataStore _rdbmsDataStore;
    private readonly IRepository<Product, Guid> _repository;

    public DeleteProductCommandHandler(IRdbmsDataStore rdbmsDataStore)
    {
        _rdbmsDataStore = rdbmsDataStore;
        _repository = rdbmsDataStore.GetRepository<Product, Guid>();
    }

    public async Task Handle(DeleteProductCommand message, CancellationToken cancellationToken)
    {
        await _repository.RemoveAsync(message.id, cancellationToken);
    }
}