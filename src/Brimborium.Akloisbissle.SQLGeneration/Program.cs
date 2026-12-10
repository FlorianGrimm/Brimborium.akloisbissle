using Brimborium.Akloisbissle.SQLAlly;

using Microsoft.SqlServer.Management;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Server;

using System.Text;

namespace Brimborium.Akloisbissle.SQLGeneration;

public class Program {

    public static async Task Main(string[] args) {
        var connectionString = GetConnectionString();
        Microsoft.Data.SqlClient.SqlConnection sqlConnection = new(connectionString);
        sqlConnection.Open();
        Microsoft.SqlServer.Management.Common.ServerConnection serverConnection = new(sqlConnection);
        Microsoft.SqlServer.Management.Smo.Server server = new(serverConnection);

        string databaseName = "TestDB";
        string tableSchema = "dbo";
        string tableName = "Hero";

        var database = server.Databases[databaseName];
        var table = database.Tables[tableName, tableSchema];
        // Microsoft.SqlServer.Management.Smo.Index? matchingIndex;

        var tableInfomation = TableInfomation.Build(table);

        {
            StringBuilder sql = new();
            SQLGenerator.GetSQLCreateTypeTable(tableInfomation, $"[dbo].[TVP_{tableName}]", sql);
            System.Console.Out.WriteLine(sql.ToString());
        }
        {
            StringBuilder sql = new();
            SQLGenerator.GetSQLEnsureProcedure($"[dbo].[{tableName}Merge]", true, sql);
            System.Console.Out.WriteLine(sql.ToString());
        }
        {
            StringBuilder sql = new();
            var listMapColumn = tableInfomation.ListPKAndData
                .Select(column => (column.Name == "Address")
                        ? MapColumn.Create2Field(column.Name.ToLower(), column.Name)
                        : MapColumn.CreateExpression($"('A' + IFNULL(({column.Name}, '') + 'O')", string.Empty, column.Name))
                .ToList();
            var mergeInfomation = MergeInfomation.Build(
                tableInfomation: tableInfomation,
                filterName: "Name",
                listMapColumn: listMapColumn);
            /*
            SQLGenerator.GetSQLProcedureMerge(
                mergeInfomation,
                $"[dbo].[{tableName}Merge]",
                $"[dbo].[TVP_{tableName}]",
                true,
                sql);
            */
            SQLGenerator.GetSQLProcedureMergeChanges(
                mergeInfomation,
                $"[dbo].[{tableName}Merge]",
                $"[dbo].[TVP_{tableName}]",
                $"[dbo].[{tableName}Audit]",
                true,
                sql);
            
            System.Console.Out.WriteLine(sql.ToString());
            /*
            SQLGenerator.GetSQLProcedureMerge(
                tableInfomation,
                $"[dbo].[{tableName}Merge]",
                $"[dbo].[TVP_{tableName}]",
                "Name",
                listMapColumn,
                true,
                sql);
            */
        }

        await Task.CompletedTask;
    }



    private static string GetConnectionString() {
        Microsoft.Data.SqlClient.SqlConnectionStringBuilder builder = new();
        builder.DataSource = ".";
        builder.InitialCatalog = "TestDB";
        builder.IntegratedSecurity = true;
        builder.TrustServerCertificate = true;
        var connectionString = builder.ToString();
        return connectionString;
    }
}
