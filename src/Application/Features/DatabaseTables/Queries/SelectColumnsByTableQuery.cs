using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application
{
    /// <summary>
    /// Get database table list request
    /// </summary>
    /// <remarks></remarks>
    public record SelectColumnsByTableQuery(string schema, string tableid) : IRequest<IEnumerable<ColumnInfo>>;

    /// <summary>
    /// Get database table list
    /// </summary>
    public class SelectColumnsByTableQueryHandler : IRequestHandler<SelectColumnsByTableQuery, IEnumerable<ColumnInfo>>
    {
        private readonly ISchemaDiscoveryService _schemaDiscoveryService;

        public SelectColumnsByTableQueryHandler(ISchemaDiscoveryService schemaDiscoveryService)
        {
            _schemaDiscoveryService = schemaDiscoveryService;
        }

        public Task<IEnumerable<ColumnInfo>> Handle(SelectColumnsByTableQuery request, CancellationToken cancellationToken)
        {
            return _schemaDiscoveryService.GetColumnsAsync(request.schema, request.tableid);
        }
    }
}