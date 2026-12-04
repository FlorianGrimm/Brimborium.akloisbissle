namespace Brimborium.Akloisbissle;

#warning WEICHEI

public sealed class AKBValueSourceSink<T>
    : AKBBaseResultSink<T>
    , IAKBResultSink<T>
    , IAKBParameterSource<T> {

    public AKBValueSourceSink(string name) : base(name) {
    }

    private AKBConnection<T>? _Connection;

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);

    /// <inheritdoc />
    IDisposable IAKBResultSink<T>.ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    /// <inheritdoc />
    bool IAKBResultSink<T>.GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    bool IAKBParameterSource<T>.GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc />
    bool IAKBParameterSource<T>.GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

}

