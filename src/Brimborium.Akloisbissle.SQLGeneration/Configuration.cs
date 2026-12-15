namespace Brimborium.Akloisbissle.SQLGeneration;

public sealed partial class ApplicationConfiguration {
    public string? ConnectionString { get; set; }
    public string? ConnectionServer { get; set; }
    public string? ConnectionDatabase { get; set; }
    public string? OutputPath { get; set; }
    public string? Configuration { get; set; }
}

public sealed partial class GenerationConfiguration {
    public string? ConnectionString { get; set; }
    public string? ConnectionServer { get; set; }
    public string? ConnectionDatabase { get; set; }
    public string? OutputPath { get; set; }
    public string? Namespace { get; set; }
    public Dictionary<string, bool> Table { get; set; } = new();
    public Dictionary<string, bool> View { get; set; } = new();
    public Dictionary<string, bool> TableType { get; set; } = new();
    public Dictionary<string, bool> StoredProcedure { get; set; } = new();
    public Dictionary<string, string> MergeDataChange { get; set; } = new();
}


public static class ConfigurationExtensions {
    public static (IConfiguration configuration, ApplicationConfiguration applicationConfiguration) GetApplicationConfiguration(string[] args) {
        ConfigurationBuilder configurationBuilder = new();
        configurationBuilder.AddCommandLine(args);
        string appsettingsJsonFQN = System.IO.Path.Combine(System.AppContext.BaseDirectory, "appsettings.json");
        configurationBuilder.AddJsonFile(appsettingsJsonFQN, optional: true, reloadOnChange: false);
        var configuration = configurationBuilder.Build();

        ApplicationConfiguration applicationConfiguration = new();
        configuration.Bind(applicationConfiguration);

        return (configuration, applicationConfiguration);
    }

    public static GenerationConfiguration GetGenerationConfiguration(string configurationFile) {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(configurationFile, optional: false, reloadOnChange: false)
            .Build();
        GenerationConfiguration generationConfiguration = new();
        configuration.Bind(generationConfiguration);
        return generationConfiguration;
    }

    extension(ApplicationConfiguration applicationConfiguration) {
        public GenerationConfiguration CombineGenerationConfiguration(
                GenerationConfiguration generationConfiguration
                ) {
            GenerationConfiguration result = new() {
                ConnectionString = generationConfiguration.ConnectionString ?? applicationConfiguration.ConnectionString,
                ConnectionServer = generationConfiguration.ConnectionServer ?? applicationConfiguration.ConnectionServer,
                ConnectionDatabase = generationConfiguration.ConnectionDatabase ?? applicationConfiguration.ConnectionDatabase,
                OutputPath = generationConfiguration.OutputPath ?? applicationConfiguration.OutputPath,
                Namespace = generationConfiguration.Namespace,
                Table = generationConfiguration.Table,
                View = generationConfiguration.View,
                TableType = generationConfiguration.TableType,
                StoredProcedure = generationConfiguration.StoredProcedure,
                MergeDataChange = generationConfiguration.MergeDataChange
            };
            return result;
        }
    }

    extension(GenerationConfiguration configuration) {
        public string GetConnectionString() {
            if (configuration.ConnectionString is { Length: > 0 }) {
                return configuration.ConnectionString;
            }
            if (configuration.ConnectionServer is { Length: > 0 } connectionServer
                && configuration.ConnectionDatabase is { Length: > 0 } connectionDatabase) {
                Microsoft.Data.SqlClient.SqlConnectionStringBuilder builder = new();
                builder.DataSource = connectionServer;
                builder.InitialCatalog = connectionDatabase;
                builder.IntegratedSecurity = true;
                builder.TrustServerCertificate = true;
                var connectionString = builder.ToString();
                return connectionString;
            }

            throw new Exception("No connection string  not Configuration::ConnectionString nor Configuration::ConnectionServer/Configuration::ConnectionDatabase specified.");
        }
    }
}