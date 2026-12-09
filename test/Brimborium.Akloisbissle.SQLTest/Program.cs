using Brimborium.Akloisbissle.SQLAlly;

namespace Brimborium.Akloisbissle.SQLTest;

public class Program {
    public static async Task Main(string[] args) {
        var connectionString = GetConnectionString();
        await ReadTable(connectionString, CancellationToken.None).ConfigureAwait(false);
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
        using Microsoft.Data.SqlClient.SqlConnection sqlConnection = new(connectionString);
        await sqlConnection.OpenAsync(cancellation).ConfigureAwait(false);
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
            """, sqlConnection);

        using Microsoft.Data.SqlClient.SqlDataReader reader = await command.ExecuteReaderAsync(cancellation).ConfigureAwait(false);

        while (await reader.ReadAsync(cancellation).ConfigureAwait(false)) {

            await reader.IsDBNullAsync((int)HeroOrder.EntityVersion).ConfigureAwait(false);

            var valueId = ValueGuid.Read(reader, (int)HeroOrder.Id);
            var valueName = ValueString.Read(reader, (int)HeroOrder.Name);
            var valueAge = ValueInt32.Read(reader, (int)HeroOrder.Age);
            var valueAddress = ValueString.Read(reader, (int)HeroOrder.Address);
            var valueCreatedAt = ValueDateTimeOffset.Read(reader, (int)HeroOrder.CreatedAt);
            var valueCreatedBy = ValueString.Read(reader, (int)HeroOrder.CreatedBy);
            var valueModifiedAt = ValueDateTimeOffset.Read(reader, (int)HeroOrder.ModifiedAt);
            var valueModifiedBy = ValueString.Read(reader, (int)HeroOrder.ModifiedBy);
            var valueEntityVersion = ValueRowVersion.Read(reader, (int)HeroOrder.EntityVersion);
            Hero item = new Hero(
                Id: valueId.Value,
                Name: valueName.Value,
                Age: valueAge.ValueQ,
                Address: valueAddress.ValueQ,
                CreatedAt: valueCreatedAt.Value,
                CreatedBy: valueCreatedBy.Value,
                ModifiedAt: valueModifiedAt.Value,
                ModifiedBy: valueModifiedBy.Value,
                EntityVersion: valueEntityVersion.Value
                );
            result.Add(item);
        }

        var nextResult = await reader.NextResultAsync(cancellation).ConfigureAwait(false);

        return result;
    }
}


public enum HeroOrder {
    Id,
    Name,
    Age,
    Address,
    CreatedAt,
    CreatedBy,
    ModifiedAt,
    ModifiedBy,
    EntityVersion
}

public record Hero(
    Guid Id,
    string Name,
    int? Age,
    string? Address,
    DateTimeOffset CreatedAt,
    string CreatedBy,
    DateTimeOffset ModifiedAt,
    string ModifiedBy,
    ulong EntityVersion);
