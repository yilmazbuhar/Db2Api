using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application
{
    /// <summary>
    /// Get database table list request
    /// </summary>
    /// <remarks></remarks>
    public record SelectTablesQuery : IRequest<IEnumerable<TableInfo>>;

    /// <summary>
    /// Get database table list
    /// </summary>
    public class SelectTablesQueryHandler : IRequestHandler<SelectTablesQuery, IEnumerable<TableInfo>>
    {
        private readonly ISchemaDiscoveryService _schemaDiscoveryService;

        public SelectTablesQueryHandler(ISchemaDiscoveryService schemaDiscoveryService)
        {
            _schemaDiscoveryService = schemaDiscoveryService;
        }

        public Task<IEnumerable<TableInfo>> Handle(SelectTablesQuery request, CancellationToken cancellationToken)
        {
            return _schemaDiscoveryService.GetTablesAsync();
        }
    }
}