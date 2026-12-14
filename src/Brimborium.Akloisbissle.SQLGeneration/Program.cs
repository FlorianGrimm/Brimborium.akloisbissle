namespace Brimborium.Akloisbissle.SQLGeneration;

public class Program {

    public static async Task<int> Main(string[] args) {
        var (configuration, applicationConfiguration) = ConfigurationExtensions.GetApplicationConfiguration(args);
        if (applicationConfiguration.Configuration is not { Length: > 0 } configurationFN) {
            System.Console.Error.WriteLine("Configuration is empty.");
            return 1;
        }
        string configurationFQN = (System.IO.Path.IsPathFullyQualified(configurationFN))
            ? configurationFN
            : System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), configurationFN);
        if (!System.IO.File.Exists(configurationFQN)) {
            System.Console.Error.WriteLine($"Configuration file ({configurationFQN}) does not exist.");
            return 1;
        }
        var generationConfiguration = ConfigurationExtensions.GetGenerationConfiguration(configurationFQN);
        var generationConfigurationCombined = applicationConfiguration.CombineGenerationConfiguration(generationConfiguration);
        CancellationTokenSource cancellationTokenSource = new();
        System.Console.CancelKeyPress += (sender, e) => {
            e.Cancel = true;
            cancellationTokenSource.Cancel();
        };
        try {
            var connection = await OpenConnectionAsync(generationConfigurationCombined, cancellationTokenSource.Token).ConfigureAwait(false);
            if (connection is null) { return 1; }

            var inputObjects = await GetInputAsync(generationConfigurationCombined, connection, cancellationTokenSource.Token).ConfigureAwait(false);

            await GenerateAsync(generationConfigurationCombined, inputObjects, cancellationTokenSource.Token).ConfigureAwait(false);

        } catch (AggregateException error) {
            System.Console.Error.WriteLine($"Error: {error.Message}");
            error.Handle((Exception innerError) => {
                System.Console.Error.WriteLine($"Error: {innerError.Message}");
                return true;
            });
            return 1;
        } catch (Exception error) {
            System.Console.Error.WriteLine($"Error: {error.Message}");
            return 1;
        }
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

#if false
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

        await Task.CompletedTask;
        return 0;
    }

#if false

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
#endif

    public static async Task<Microsoft.Data.SqlClient.SqlConnection> OpenConnectionAsync(
        GenerationConfiguration configuration,
        CancellationToken cancellation) {
        var connectionString = configuration.GetConnectionString();
        Microsoft.Data.SqlClient.SqlConnection sqlConnection = new(connectionString);
        await sqlConnection.OpenAsync(cancellation).ConfigureAwait(false);
        return sqlConnection;
    }

    public static async Task<InputObjects> GetInputAsync(
        GenerationConfiguration configuration,
        Microsoft.Data.SqlClient.SqlConnection connection,
        CancellationToken cancellation) {
        await Task.CompletedTask;
        if (configuration.OutputPath is not { Length: > 0 } outputPath) {
            throw new Exception("Configuration::OutputPath is empty.");
        }

        if (!System.IO.Path.IsPathFullyQualified(outputPath)) {
            outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), outputPath);
            configuration.OutputPath = outputPath;
        }

        if (!System.IO.Directory.Exists(outputPath)) {
            throw new Exception($"Configuration::OutputPath ({outputPath}) does not exists.");
        }

        if (configuration.Namespace is not { Length: > 0 } @namespace) {
            throw new Exception("Configuration::Namespace is empty.");
        }

        InputObjects result = new();

        Microsoft.SqlServer.Management.Common.ServerConnection serverConnection = new(connection);
        Microsoft.SqlServer.Management.Smo.Server server = new(serverConnection);
        var databaseName = connection.Database;
        var database = server.Databases[databaseName];

        {
            System.Console.Out.WriteLine("Table:");
            foreach (Microsoft.SqlServer.Management.Smo.Table table in database.Tables) {
                var tableName = AKBSqlName.CreateForObject(table.Schema, table.Name);
                if (configuration.Table.TryGetValue(tableName.QName, out var includeTable)) {
                    if (includeTable) {
                        // OK
                    } else {
                        continue;
                    }
                } else {
                    if (table.IsSystemObject) { continue; }
                    System.Console.Out.WriteLine($"  \"{tableName.QName}\": false,");
                }

                var tableInfomation = AKBTableInfomation.Build(table);
                result.ListTableInfomation.Add(tableInfomation);
            }
            System.Console.Out.WriteLine("");
        }

        {
            System.Console.Out.WriteLine("TableType:");
            foreach (Microsoft.SqlServer.Management.Smo.UserDefinedTableType userDefinedTableType in database.UserDefinedTableTypes) {
                var userDefinedTableTypeName = AKBSqlName.CreateForObject(userDefinedTableType.Schema, userDefinedTableType.Name);
                if (configuration.TableType.TryGetValue(userDefinedTableTypeName.QName, out var includeTable)) {
                    if (includeTable) {
                        // OK
                    } else {
                        continue;
                    }
                } else {
                    if (userDefinedTableTypeName.SchemaName == "sys") { continue; }
                    System.Console.Out.WriteLine($"  \"{userDefinedTableTypeName.QName}\": false,");
                }

                var tableTypeInformation = AKBUserDefinedTableInfomation.Build(userDefinedTableType);
                result.ListUserDefinedTableInfomation.Add(tableTypeInformation);
            }
            System.Console.Out.WriteLine("");
        }

        {
            System.Console.Out.WriteLine("StoredProcedure:");
            foreach (Microsoft.SqlServer.Management.Smo.StoredProcedure storedProcedure in database.StoredProcedures) {
                var storedProcedureName = AKBSqlName.CreateForObject(storedProcedure.Schema, storedProcedure.Name);
                if (configuration.StoredProcedure.TryGetValue(storedProcedureName.QName, out var includeTable)) {
                    if (includeTable) {
                        // OK
                    } else {
                        continue;
                    }
                } else {
                    if (storedProcedure.IsSystemObject) { continue; }
                    if (storedProcedureName.SchemaName == "sys") { continue; }
                    System.Console.Out.WriteLine($"  \"{storedProcedureName.QName}\": false,");
                }

                var storedProcedureParameterInformation = AKBStoredProcedureParameterInformation.Build(storedProcedure);
                result.ListStoredProcedureParameterInformation.Add(storedProcedureParameterInformation);
            }
            System.Console.Out.WriteLine("");
        }
        return result;
    }

    public sealed class InputObjects {
        public List<AKBTableInfomation> ListTableInfomation { get; set; } = new();
        public List<AKBUserDefinedTableInfomation> ListUserDefinedTableInfomation { get; set; } = new();
        public List<AKBStoredProcedureParameterInformation> ListStoredProcedureParameterInformation { get; set; } = new();
    }

    public static async Task GenerateAsync(
        GenerationConfiguration configuration,
        InputObjects inputObjects,
        CancellationToken cancellation) {
        await GenerateTableAsync(configuration, inputObjects, cancellation);
        await GenerateTableTypeAsync(configuration, inputObjects, cancellation);
        await GenerateStoredProcedureAsync(configuration, inputObjects, cancellation);
    }

    public static async Task GenerateTableAsync(
        GenerationConfiguration configuration,
        InputObjects inputObjects,
        CancellationToken cancellation) {
        var namespaceName = configuration.Namespace ?? string.Empty;
        foreach (var tableInfomation in inputObjects.ListTableInfomation) {
            {
                StringBuilder code = new();
                var className = TypeInfomationExtension.CSharpNormalizeName(tableInfomation.Name.SchemaName, tableInfomation.Name.Name);
                var classInfomation = tableInfomation.BuildClassInfomation(
                    namespaceName: namespaceName,
                    className: className
                    );
                AKBCSharpGenerator.GetCSPocoClass(
                    collectionInfomation: tableInfomation,
                    classInfomation: classInfomation,
                    code: code);
                // System.Console.Out.WriteLine(code.ToString());
                if (configuration.OutputPath is { Length: > 0 } outputPath) {
                    var fileName = $"{classInfomation.Name.Name}.cs";
                    System.Console.Out.WriteLine(fileName);
                    await System.IO.File.WriteAllTextAsync(
                        System.IO.Path.Combine(outputPath, fileName),
                        code.ToString(),
                        cancellation);
                }
            }
            {
                
                AKBSqlName tvpName = AKBSqlName.CreateForObject(
                    tableInfomation.Name.SchemaName, 
                    $"TVP_{tableInfomation.Name.Name}");
                if (inputObjects.ListUserDefinedTableInfomation.FirstOrDefault(t => t.Name.QName == tvpName.QName) is { } tvpInput) {
                    var tvpMerge = AKBSqlName.CreateForObject(
                        tableInfomation.Name.SchemaName,
                        $"{tableInfomation.Name.Name}Merge");
                    var tableDataChange = AKBSqlName.CreateForObject(
                        tableInfomation.Name.SchemaName,
                        $"{tableInfomation.Name.Name}DataChange");
                    StringBuilder code = new();
                    var listMapColumn = tableInfomation.ListAllColumn
                        .Where(column => column.SqlDataType != SqlDataType.Timestamp)
                        .Select(column => AKBMapColumn.CreateSameName(column.Name))
                        .ToList();

                    var mergeInfomation = MergeInfomation.Build(
                        tableInfomation: tableInfomation,
                        filterName: "Name",
                        listMapColumn: listMapColumn);

                    AKBSqlGenerator.GetSQLEnsureProcedure(tvpMerge.QName, true, code);

                    AKBSqlGenerator.GetSQLProcedureMergeChanges(
                        mergeInfomation: mergeInfomation,
                        name: tvpMerge.QName,
                        tvpname: tvpName.QName,
                        tableDataChange: tableDataChange.QName,
                        addGO: true,
                        result: code);

                    // System.Console.Out.WriteLine(code.ToString());
                    if (configuration.OutputPath is { Length: > 0 } outputPath) {
                        string fileName = $"{tableInfomation.Name.Name}Merge.sql";
                        System.Console.Out.WriteLine(fileName);
                        await System.IO.File.WriteAllTextAsync(System.IO.Path.Combine(outputPath, fileName), code.ToString(), cancellation);
                    }
                }
            }
        }
    }

    public static async Task GenerateTableTypeAsync(
        GenerationConfiguration configuration,
        InputObjects inputObjects,
        CancellationToken cancellation) {
        var namespaceName = configuration.Namespace ?? string.Empty;
        foreach (var userDefinedTableTypeInformation in inputObjects.ListUserDefinedTableInfomation) {
            var className = TypeInfomationExtension.CSharpNormalizeName(userDefinedTableTypeInformation.Name.SchemaName, userDefinedTableTypeInformation.Name.Name);
            var classInfomation = userDefinedTableTypeInformation.BuildClassInfomation(
                namespaceName: namespaceName,
                className: className
                );
            {
                StringBuilder code = new();
                AKBCSharpGenerator.GetCSPocoRecord(
                    collectionInfomation: userDefinedTableTypeInformation,
                    classInfomation: classInfomation,
                    code: code);
                // System.Console.Out.WriteLine(code.ToString());
                if (configuration.OutputPath is { Length: > 0 } outputPath) {
                    var fileName = $"{classInfomation.Name.Name}.cs";
                    System.Console.Out.WriteLine(fileName);
                    await System.IO.File.WriteAllTextAsync(System.IO.Path.Combine(outputPath, fileName), code.ToString(), cancellation);
                }
            }
            {
                StringBuilder code = new();
                var name = AKBCSharpName.Create(
                        namespaceName: namespaceName,
                        name: $"{classInfomation.Name.Name}TableDefinition"
                    );
                AKBCSharpGenerator.GetCSClassAKBSqlDefinitionCollection(
                    collectionInfomation: userDefinedTableTypeInformation,
                    classInfomation: classInfomation,
                    name: name,
                    code: code);
                // System.Console.Out.WriteLine(code.ToString());
                if (configuration.OutputPath is { Length: > 0 } outputPath) {
                    await System.IO.File.WriteAllTextAsync(
                        System.IO.Path.Combine(outputPath, $"{name.Name}.cs"),
                        code.ToString(),
                        cancellation);
                }
            }
        }
    }

    public static async Task GenerateStoredProcedureAsync(
        GenerationConfiguration configuration,
        InputObjects inputObjects,
        CancellationToken cancellation) {
        var namespaceName = configuration.Namespace ?? string.Empty;
        foreach (var storedProcedureParameterInformation in inputObjects.ListStoredProcedureParameterInformation) {
            var classInfomation = storedProcedureParameterInformation.BuildClassInfomation(
                namespaceName: namespaceName,
                className: storedProcedureParameterInformation.Name.Name
                );
            {
                StringBuilder code = new();
                AKBCSharpGenerator.GetCSPocoRecord(
                    collectionInfomation: (AKBCollectionInfomation)storedProcedureParameterInformation,
                    classInfomation: classInfomation,
                    code: code);
                // System.Console.Out.WriteLine(code.ToString());
                if (configuration.OutputPath is { Length: > 0 } outputPath) {
                    var fileName = $"{classInfomation.Name.Name}.cs";
                    System.Console.Out.WriteLine(fileName);
                    await System.IO.File.WriteAllTextAsync(System.IO.Path.Combine(outputPath, fileName), code.ToString(), cancellation);
                }
            }
            {
                StringBuilder code = new();
                var name = AKBCSharpName.Create(
                        namespaceName: namespaceName,
                        name: $"{classInfomation.Name.Name}TableDefinition"
                    );
                AKBCSharpGenerator.GetCSClassAKBSqlDefinitionCollection(
                    collectionInfomation: (AKBCollectionInfomation)storedProcedureParameterInformation,
                    classInfomation: classInfomation,
                    name: name,
                    code: code);

                // System.Console.Out.WriteLine(code.ToString());
                if (configuration.OutputPath is { Length: > 0 } outputPath) {
                    var fileName = $"{name.Name}.cs";
                    System.Console.Out.WriteLine(fileName);
                    await System.IO.File.WriteAllTextAsync(System.IO.Path.Combine(outputPath, fileName), code.ToString(), cancellation);
                }
            }
        }
    }
}