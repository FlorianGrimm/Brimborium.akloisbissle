namespace Brimborium.Akloisbissle;

public sealed class AKBParameterResult<T> 
    : AKBBaseResultSink<T>
    , IAKBResultSink<T>
    , IAKBParameterSource<T> {

    public AKBParameterResult(string name) : base(name) {
    }

    private AKBConnection<T>? _Connection;

    public void OnConnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);
    }

    public void OnDisconnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);
    }

    /// <inheritdoc />
    public bool GetIsConnected() => this.IsDone;

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public Task NextValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    public Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    public Task ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    public Task ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);
}
