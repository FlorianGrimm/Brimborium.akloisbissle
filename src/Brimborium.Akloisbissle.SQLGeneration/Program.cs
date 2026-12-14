using Brimborium.Akloisbissle.SQLAlly;

using Microsoft.SqlServer.Management;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Server;

using System.Runtime.CompilerServices;
using System.Text;

namespace Brimborium.Akloisbissle.SQLGeneration;

public class Program {

    public static async Task Main(string[] args) {

        string solutionRootFQN = GetSolutionRoot();
        string projectRootPath = System.IO.Path.Combine(solutionRootFQN, "test", "Brimborium.Akloisbissle.SQLTest");

        var connectionString = GetConnectionString();
        CancellationToken cancellation = CancellationToken.None;
        Microsoft.Data.SqlClient.SqlConnection sqlConnection = new(connectionString);
        sqlConnection.Open();
        Microsoft.SqlServer.Management.Common.ServerConnection serverConnection = new(sqlConnection);
        Microsoft.SqlServer.Management.Smo.Server server = new(serverConnection);

        string namespaceName = "Brimborium.Akloisbissle.SQLTest";
        string databaseName = "TestDB";
        var tableName = AKBSqlName.CreateForObject("dbo", "Hero");
        var tableTypeName = AKBSqlName.CreateForObject("dbo", "TVP_Hero");
        var storedProcedureMergeName = AKBSqlName.CreateForObject("dbo", "HeroMerge");

        var database = server.Databases[databaseName];
        var table = database.Tables[tableName.Name, tableName.SchemaName];
        var userDefinedTableType = database.UserDefinedTableTypes[tableTypeName.Name, tableTypeName.SchemaName];
        var storedProcedureMerge = database.StoredProcedures[storedProcedureMergeName.Name, storedProcedureMergeName.SchemaName];
        var tableInfomation = AKBTableInfomation.Build(table);
        var tableTypeInfomation = AKBUserDefinedTableInfomation.Build(userDefinedTableType);
        var storedProcedureParameterInformation = AKBStoredProcedureParameterInformation.Build(storedProcedureMerge);
#if false

        {
            StringBuilder sql = new();
            SQLGenerator.GetSQLCreateTypeTable(tableInfomation, $"[dbo].[TVP_{tableName}]", sql);
            System.Console.Out.WriteLine(sql.ToString());
        }
#endif
#if false
        {
            StringBuilder sql = new();
            SQLGenerator.GetSQLEnsureProcedure($"[dbo].[{tableName}Merge]", true, sql);
            System.Console.Out.WriteLine(sql.ToString());
        }
#endif
#if false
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

            SQLGenerator.GetSQLProcedureMerge(
                mergeInfomation: mergeInfomation,
                name: $"[dbo].[{tableName}Merge]",
                tvpname: $"[dbo].[TVP_{tableName}]",
                addGO: true,
                result: sql);

            System.Console.Out.WriteLine(sql.ToString());

        }
#endif
#if false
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

            SQLGenerator.GetSQLProcedureMergeChanges(
                mergeInfomation: mergeInfomation,
                name: $"[dbo].[{tableName}Merge]",
                tvpname: $"[dbo].[TVP_{tableName}]",
                tableDataChange: $"[dbo].[{tableName}DataChanges]",
                addGO: true,
                result: sql);

            System.Console.Out.WriteLine(sql.ToString());
        }
#endif

#if false
        {
            StringBuilder code = new();
            var classInfomation = tableInfomation.BuildClassInfomation(
                namespaceName: "Brimborium.Akloisbissle.SQLTest",
                className: tableName
                );
            CSGenerator.GetCSPocoClass(
                tableInfomation: tableInfomation,
                classInfomation: classInfomation,
                code: code);
            System.Console.Out.WriteLine(code.ToString());
        }
#endif

#if false
        {
            var sqlInfomation = tableInfomation;
            var classInfomation = sqlInfomation.BuildClassInfomation(
                namespaceName: namespaceName,
                className: sqlInfomation.Name.Name
                );
            {
                StringBuilder code = new();
                AKBCSharpGenerator.GetCSPocoRecord(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    code: code);
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{classInfomation.Name.Name}.cs"),
                    code.ToString(),
                    cancellation);
            }
            {
                StringBuilder code = new();
                var name = AKBCSharpName.Create(
                        namespaceName: namespaceName,
                        name: $"{classInfomation.Name.Name}TableDefinition"
                    );
                AKBCSharpGenerator.GetCSClassAKBSqlDefinitionCollection(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    name: name,
                    code: code);
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{name.Name}.cs"),
                    code.ToString(),
                    cancellation);
                System.Console.Out.WriteLine(code.ToString());
            }
        }
#endif

#if true
        {
            var sqlInfomation = tableTypeInfomation;
            var classInfomation = sqlInfomation.BuildClassInfomation(
                namespaceName: namespaceName,
                className: sqlInfomation.Name.Name
                );
            {
                StringBuilder code = new();
                AKBCSharpGenerator.GetCSPocoRecord(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    code: code);
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{classInfomation.Name.Name}.cs"),
                    code.ToString(),
                    cancellation);
            }
            {
                StringBuilder code = new();
                var name = AKBCSharpName.Create(
                        namespaceName: namespaceName,
                        name: $"{classInfomation.Name.Name}TableDefinition"
                    );
                AKBCSharpGenerator.GetCSClassAKBSqlDefinitionCollection(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    name: name,
                    code: code);
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{name.Name}.cs"),
                    code.ToString(),
                    cancellation);
                System.Console.Out.WriteLine(code.ToString());
            }
        }
#endif

#if true
        {
            var sqlInfomation = storedProcedureParameterInformation;
            var classInfomation = sqlInfomation.BuildClassInfomation(
                namespaceName: namespaceName,
                className: sqlInfomation.Name.Name
                );
            {
                StringBuilder code = new();
                AKBCSharpGenerator.GetCSPocoRecord(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    code: code);
                // System.Console.Out.WriteLine(code.ToString());
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{classInfomation.Name.Name}.cs"),
                    code.ToString(),
                    cancellation);
            }
            {
                StringBuilder code = new();
                var name = AKBCSharpName.Create(
                        namespaceName: namespaceName,
                        name: $"{classInfomation.Name.Name}TableDefinition"
                    );
                AKBCSharpGenerator.GetCSClassAKBSqlDefinitionCollection(
                    collectionInfomation: sqlInfomation,
                    classInfomation: classInfomation,
                    name: name,
                    code: code);
                //System.Console.Out.WriteLine(code.ToString());
                await System.IO.File.WriteAllTextAsync(
                    System.IO.Path.Combine(projectRootPath, $"{name.Name}.cs"),
                    code.ToString(),
                    cancellation);
            }
        }
#endif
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

    private static string GetSolutionRoot() {
        string result = GetFilePath();
        for (int i = 0; i < 3; i++) {
            result = System.IO.Path.GetDirectoryName(result) ?? string.Empty;
        }
        return result;
        static string GetFilePath([CallerFilePath] string callerFilePath = "") => callerFilePath;
    }
}
