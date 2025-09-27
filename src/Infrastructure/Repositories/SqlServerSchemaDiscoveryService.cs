using System.Data;
using Dapper;
using Db2Api.Application;
using Db2Api.Core;

public class SqlServerSchemaDiscoveryService : ISchemaDiscoveryService
{
    private readonly IDbConnection _connection;

    public SqlServerSchemaDiscoveryService(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<IEnumerable<TableInfo>> GetTablesAsync()
    {
        const string query = @"
            SELECT TABLE_SCHEMA AS [Schema], TABLE_NAME AS [TableName]
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_TYPE = 'BASE TABLE'";
        
        return await _connection.QueryAsync<TableInfo>(query);
    }

    public async Task<IEnumerable<ColumnInfo>> GetColumnsAsync(string schema, string tableName)
    {
        const string query = @"
            SELECT 
                c.COLUMN_NAME AS ColumnName,
                c.DATA_TYPE AS DataType,
                CASE WHEN c.IS_NULLABLE = 'YES' THEN 1 ELSE 0 END AS IsNullable,
                CASE WHEN k.COLUMN_NAME IS NOT NULL THEN 1 ELSE 0 END AS IsPrimaryKey,
                COLUMNPROPERTY(OBJECT_ID(c.TABLE_SCHEMA + '.' + c.TABLE_NAME), c.COLUMN_NAME, 'IsIdentity') AS IsAutoIncrement,
                c.CHARACTER_MAXIMUM_LENGTH AS MaxLength,
                c.NUMERIC_PRECISION AS NumericPrecision,
                c.NUMERIC_SCALE AS NumericScale,
                COLUMN_DEFAULT AS DefaultValue
            FROM INFORMATION_SCHEMA.COLUMNS c
            LEFT JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE k 
                ON c.TABLE_SCHEMA = k.TABLE_SCHEMA 
                AND c.TABLE_NAME = k.TABLE_NAME 
                AND c.COLUMN_NAME = k.COLUMN_NAME
            WHERE c.TABLE_SCHEMA = @Schema AND c.TABLE_NAME = @TableName";

        return await _connection.QueryAsync<ColumnInfo>(query, new { Schema = schema, TableName = tableName });
    }
}