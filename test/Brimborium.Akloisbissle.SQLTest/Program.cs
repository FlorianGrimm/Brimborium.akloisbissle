using Brimborium.Akloisbissle.SQLAlly;

namespace Brimborium.Akloisbissle.SQLTest;

public class Program {
    public static async Task Main(string[] args) {
        var connectionString = GetConnectionString();
        await TestExecute(connectionString, CancellationToken.None).ConfigureAwait(false);
        await ReadTable(connectionString, CancellationToken.None).ConfigureAwait(false);
    }

    private static async Task TestExecute(string connectionString, CancellationToken cancel) {

        var parameterDef = ProcedureDboHeroMergeParameter.Instance;
        var tableDboTVPHero = UdtDboTVPHero.Instance;

        AKBSqlConnectionString akbSqlConnectionString = new() { ConnectionString = connectionString };
        var connection = await akbSqlConnectionString.OpenTransactionAsync(cancel).ConfigureAwait(false);

        using var proc = connection.CreateCommand(parameterDef);

        var listSource = tableDboTVPHero.GetStructuredSchema();
        for (int i = 0; i < 10; i++) {
            var id = Guid.NewGuid();
            listSource.NewRecord()
                .Set(tableDboTVPHero.ColumnId, id)
                .Set(tableDboTVPHero.ColumnName, $"c")
                .Set(tableDboTVPHero.ColumnAge, 1)
                .Set(tableDboTVPHero.ColumnAddress, "Address")
                .Set(tableDboTVPHero.ColumnCreatedAt, System.DateTimeOffset.Now)
                .Set(tableDboTVPHero.ColumnCreatedBy, "test")
                .Set(tableDboTVPHero.ColumnModifiedAt, System.DateTimeOffset.Now)
                .Set(tableDboTVPHero.ColumnModifiedBy, "test");
        }

        proc.AddParameter(parameterDef.ColumnSource, listSource);
        proc.AddParameter(parameterDef.ColumnFilter, "c");

        await proc.ExecuteNonQueryAsync(cancel).ConfigureAwait(false);

        await connection.CommitAsync(cancel).ConfigureAwait(false);
    }

    private static string GetConnectionString() {
        Microsoft.Data.SqlClient.SqlConnectionStringBuilder builder = new();
        builder.DataSource = "localhost";
        builder.InitialCatalog = "TestDB";
        builder.IntegratedSecurity = true;
        builder.TrustServerCertificate = true;
        var connectionString = builder.ToString();
        return connectionString;
    }

    private static async Task<List<Hero>> ReadTable(string connectionString, CancellationToken cancellation) {
        List<Hero> result = new();
        AKBSqlConnectionString akbSqlConnectionString = new() { ConnectionString = connectionString };
        using var connection = await akbSqlConnectionString.OpenTransactionAsync(cancellation).ConfigureAwait(false);
        using Microsoft.Data.SqlClient.SqlCommand command = new(
            """
            SELECT
                [Id]
                ,[Name]
                ,[Age]
                ,[Address]
                ,[CreatedAt]
                ,[CreatedBy]
                ,[ModifiedAt]
                ,[ModifiedBy]
                ,[EntityVersion]
            FROM [dbo].[Hero];
            """, connection.Connection) { 
            CommandType = System.Data.CommandType.Text
        };

        using Microsoft.Data.SqlClient.SqlDataReader reader = await command.ExecuteReaderAsync(cancellation).ConfigureAwait(false);
        var listHero = await HeroTableDefinition.Instance.ReadAsync(reader, cancellation).ConfigureAwait(false);
        var nextResult = await reader.NextResultAsync(cancellation).ConfigureAwait(false);

        //HeroTableDefinition.Instance

        return listHero;
    }
}

public enum TableDboTVPHeroOrder {
    Id,
    Name,
    Age,
    Address,
    CreatedAt,
    CreatedBy,
    ModifiedAt,
    ModifiedBy
}
public sealed class UdtDboTVPHero : AKBSqlDefinitionCollection {
    public static UdtDboTVPHero Instance { get; } = new();
    public readonly AKBValueUniqueIdentifier ColumnId = new("Id", (int)TableDboTVPHeroOrder.Id);
    public readonly AKBValueNVarChar ColumnName = new("Name", (int)TableDboTVPHeroOrder.Name, 200);
    public readonly AKBValueIntQ ColumnAge = new("Age", (int)TableDboTVPHeroOrder.Age);
    public readonly AKBValueNVarCharQ ColumnAddress = new("Address", (int)TableDboTVPHeroOrder.Address, -1);
    public readonly AKBValueDateTimeOffset ColumnCreatedAt = new("CreatedAt", (int)TableDboTVPHeroOrder.CreatedAt);
    public readonly AKBValueNVarChar ColumnCreatedBy = new("CreatedBy", (int)TableDboTVPHeroOrder.CreatedBy, 100);
    public readonly AKBValueDateTimeOffset ColumnModifiedAt = new("ModifiedAt", (int)TableDboTVPHeroOrder.ModifiedAt);
    public readonly AKBValueNVarChar ColumnModifiedBy = new("ModifiedBy", (int)TableDboTVPHeroOrder.ModifiedBy, 100);

    public UdtDboTVPHero() : base("dbo", "TVP_Hero") {
        this.ListColumn = [
            this.ColumnId,
            this.ColumnName,
            this.ColumnAge,
            this.ColumnAddress,
            this.ColumnCreatedAt,
            this.ColumnCreatedBy,
            this.ColumnModifiedAt,
            this.ColumnModifiedBy
            ];
    }
}


public sealed class ProcedureDboHeroMergeParameter : AKBSqlDefinitionCollection {
    public static ProcedureDboHeroMergeParameter Instance { get; } = new();
    public readonly AKBValueStructured ColumnSource = new("@source", 0, UdtDboTVPHero.Instance.QName);
    public readonly AKBValueNVarChar ColumnFilter = new("@filter", 1, 200);

    public ProcedureDboHeroMergeParameter() : base("dbo", "HeroMerge") {
        this.ListColumn = [
            this.ColumnSource,
            this.ColumnFilter
            ];
    }
}