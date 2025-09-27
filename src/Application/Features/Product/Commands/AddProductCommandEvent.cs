using MediatR;
using Tb.Queue.RabbitMQ;

namespace Db2Api.Application;

public class UpdateProductPriceCommandEvent : INotification
{
    public UpdateProductPriceCommandEvent(Guid id, decimal price)
    {
        Id = id;
        Price = price;
    }

    public Guid Id { get; set; }
    public decimal Price { get; set; }
}

public class AddProductCommandEventHandler : INotificationHandler<UpdateProductPriceCommandEvent>
{
    //private readonly RabbitMQConnection _rabbitMqConnection;
    private readonly IProducer _producer;

    public AddProductCommandEventHandler(IProducer producer)
    {
        _producer = producer;
    }

    public Task Handle(UpdateProductPriceCommandEvent notification, CancellationToken cancellationToken)
    {
        _producer.PublishMessage("procuct_exchange", "product_price", 
            notification, false, false, null, null);

        return Task.CompletedTask;
    }
}