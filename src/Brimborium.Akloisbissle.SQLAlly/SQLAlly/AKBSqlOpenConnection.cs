namespace Brimborium.Akloisbissle.SQLAlly;

public sealed class AKBSqlOpenConnection : IDisposable {
    public AKBSqlOpenConnection(
        Microsoft.Data.SqlClient.SqlConnection connection,
        Microsoft.Data.SqlClient.SqlTransaction? transaction) {
        this._Connection = connection;
        this._Transaction = transaction;
    }

    private SqlConnection? _Connection;
    private SqlTransaction? _Transaction;
    public SqlConnection Connection => this._Connection ?? throw new ObjectDisposedException("Connection");
    public SqlTransaction Transaction => this._Transaction ?? throw new ObjectDisposedException("Transaction");
    public AKBTransactionState State { get; set; }

    public Microsoft.Data.SqlClient.SqlCommand CreateCommand(
        string commandText,
        System.Data.CommandType commandType = System.Data.CommandType.StoredProcedure
        ) {
        Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand();
        command.Connection = this._Connection;
        if (this._Transaction is { } transaction) {
            command.Transaction = transaction;
        }
        command.CommandType = commandType;
        command.CommandText = commandText;
        return command;
    }

    public Microsoft.Data.SqlClient.SqlCommand CreateCommand(
        AKBSqlDefinitionCollection storedProcedure
        ) {
        Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand();
        command.Connection = this._Connection;
        if (this._Transaction is { } transaction) {
            command.Transaction = transaction;
        }
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.CommandText = storedProcedure.QName;
        return command;
    }

    public async Task RollbackAsync(CancellationToken cancellation) {
        await this.Transaction.RollbackAsync(cancellation).ConfigureAwait(false);
        this.State = AKBTransactionState.RolledBack;
    }

    public async Task CommitAsync(CancellationToken cancellation) {
        await this.Transaction.CommitAsync(cancellation).ConfigureAwait(false);
        this.State = AKBTransactionState.Committed;
    }

    private void Dispose(bool disposing) {
        try {
            if (this.State == AKBTransactionState.Open && this._Transaction is { } transaction) {
                this.State = AKBTransactionState.RolledBack;
                transaction.Rollback();
            }
        } catch {
            // this will hurt you because you forgotten
        }
        using (var c = this.Connection) {
            using (var t = this.Transaction) {
                if (disposing) {
                    this._Transaction = null;
                    this._Connection = null;
                }
            }
        }
    }

    ~AKBSqlOpenConnection() {
        try {
            this.Dispose(disposing: false);
        } catch {
            // this will fail because its the wrong thread, but we don't care, we just want to clean up the connection
        }
    }

    public void Dispose() {
        this.Dispose(disposing: true);
        System.GC.SuppressFinalize(this);
    }
}

public enum AKBTransactionState { Open, Committed, RolledBack }
