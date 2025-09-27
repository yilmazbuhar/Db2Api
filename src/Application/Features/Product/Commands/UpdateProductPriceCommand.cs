using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application;

public record UpdateProductPriceCommand(Guid id, decimal price) : IRequest<bool>;

public class UpdateProductPriceCommandHandler : IRequestHandler<UpdateProductPriceCommand, bool>
{
    private readonly IPublisher _publisher;
    private readonly IRdbmsDataStore _rdbmsDataStore;
    private readonly IRepository<Product, Guid> _repository;

    public UpdateProductPriceCommandHandler(IRdbmsDataStore rdbmsDataStore,
        IPublisher publisher)
    {
        _rdbmsDataStore = rdbmsDataStore;
        _publisher = publisher;
        _repository = rdbmsDataStore.GetRepository<Product, Guid>();
    }

    public async Task<bool> Handle(UpdateProductPriceCommand message, CancellationToken cancellationToken)
    {
        var product = await _repository.GetAsync(message.id, cancellationToken);
        product.Price = message.price;

        await _repository.Update(product);

        await _publisher.Publish(new UpdateProductPriceCommandEvent(message.id, message.price), cancellationToken);

        return true;
    }
}