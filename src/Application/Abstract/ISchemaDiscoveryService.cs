using Db2Api.Core;

namespace Db2Api.Application;

public interface ISchemaDiscoveryService
{
    Task<IEnumerable<TableInfo>> GetTablesAsync();
    Task<IEnumerable<ColumnInfo>> GetColumnsAsync(string schema, string tableName);
}

