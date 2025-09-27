using Db2Api.Core;
using MediatR;

namespace Db2Api.Application;

public class CreateDatabaseSetupCommand : IRequest
{
    public TableInfo[] Tables { get; set; }
}

public class CreateDatabaseSetupCommandHandler : IRequestHandler<CreateDatabaseSetupCommand>
{
    private readonly IMediator _mediator;
    public CreateDatabaseSetupCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public Task Handle(CreateDatabaseSetupCommand request, CancellationToken cancellationToken)
    {
        //_mediator.Send(new SelectColumnsByTableQuery())
        
        throw new NotImplementedException();
    }
}