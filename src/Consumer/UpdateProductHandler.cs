using Tb.Queue.RabbitMQ;

namespace Db2Api.Consumer;

public class UpdateProductHandler : BaseMessageHandler
{
    public override Task<Acknowledgement> HandleMessageAsync(BasicMessage message, CancellationToken cancellationToken = new CancellationToken())
    {
        throw new NotImplementedException();
    }
}