namespace Brimborium.Akloisbissle.Blocks;

public sealed class AKBResultSink<T> 
    : AKBBaseNextConnectionPoint<T>
    , IAKBResultSink<T>
    , IAKBNextBlock<T> {
    public AKBResultSink(string name) : base(name) { }

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    IDisposable IAKBResultSink<T>.ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    /// <inheritdoc />
    public Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);
}
