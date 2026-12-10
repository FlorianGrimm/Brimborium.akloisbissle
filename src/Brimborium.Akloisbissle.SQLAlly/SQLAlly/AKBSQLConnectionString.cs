namespace Brimborium.Akloisbissle.SQLAlly;

public class AKBSqlConnectionString {
    public AKBSqlConnectionString() {
        this.ConnectionString = string.Empty;
    }

    public AKBSqlConnectionString Clone() {
        return new AKBSqlConnectionString() {
            ConnectionCountLimit = this.ConnectionCountLimit,
            ConnectionString = this.ConnectionString,
        };
    }

    public int ConnectionCountLimit { get; set; }
    public string ConnectionString { get; set; }
}

public static class AKBConnectionStringExtension {
    extension(AKBSqlConnectionString connectionString) {
        public AKBSqlConnectionString Clone() {
            return new AKBSqlConnectionString() {
                ConnectionCountLimit = connectionString.ConnectionCountLimit,
                ConnectionString = connectionString.ConnectionString,
            };
        }


        public async Task<AKBSqlOpenConnection> OpenConnectionAsync(
            CancellationToken cancellation
            ) {
            var sqlConnection = new Microsoft.Data.SqlClient.SqlConnection(
                connectionString.ConnectionString);
            await sqlConnection.OpenAsync(cancellation).ConfigureAwait(false);
            return new AKBSqlOpenConnection(sqlConnection, null);
        }

        public async Task<AKBSqlOpenConnection> OpenTransactionAsync(
            CancellationToken cancellation
            ) {
            var sqlConnection = new Microsoft.Data.SqlClient.SqlConnection(
                connectionString.ConnectionString);
            await sqlConnection.OpenAsync(cancellation).ConfigureAwait(false);
            var transaction = await sqlConnection.BeginTransactionAsync(cancellation).ConfigureAwait(false);
            return new AKBSqlOpenConnection(sqlConnection, (Microsoft.Data.SqlClient.SqlTransaction)transaction);
        }
    }
}