using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;

namespace OlavaraAPI.Infrastructure.Logging
{
    public static class SerilogConfiguration
    {
        public static Serilog.Core.Logger CreateLogger(IConfiguration configuration)
        {
            var columnOptions = new ColumnOptions();
            columnOptions.Store.Remove(StandardColumn.MessageTemplate);
            columnOptions.Store.Remove(StandardColumn.Properties);
            columnOptions.TimeStamp.ColumnName = "TimeStamp";
            columnOptions.Message.ColumnName = "Message";
            columnOptions.Exception.ColumnName = "Exception";
            columnOptions.Level.ColumnName = "Level";
            columnOptions.AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn
                {
                    ColumnName = "UserName",
                    DataType = SqlDbType.NVarChar,
                    DataLength = 200
                },
                new SqlColumn
                {
                    ColumnName = "UserId",
                    DataType = SqlDbType.NVarChar,
                    DataLength = 100
                },
                new SqlColumn
                {
                    ColumnName = "RequestPath",
                    DataType = SqlDbType.NVarChar,
                    DataLength = 500
                },
                new SqlColumn
                {
                    ColumnName = "IPAddress",
                    DataType = SqlDbType.NVarChar,
                    DataLength = 100
                },
                new SqlColumn
                {
                    ColumnName = "MachineName",
                    DataType = SqlDbType.NVarChar,
                    DataLength = 200
                },
                new SqlColumn
{
    ColumnName = "CorrelationId",
    DataType = SqlDbType.NVarChar,
    DataLength = 100
}
            };

            return new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("MachineName", Environment.MachineName)
                .WriteTo.MSSqlServer(
                    connectionString: configuration.GetConnectionString("DefaultConnection"),
                    sinkOptions: new MSSqlServerSinkOptions
                    {
                        TableName = "ErrorLogs",
                        SchemaName = "dbo",
                        AutoCreateSqlTable = false
                    },
                    columnOptions: columnOptions)
                .CreateLogger();
        }
    }
}