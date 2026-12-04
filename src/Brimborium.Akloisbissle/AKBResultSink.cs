namespace Brimborium.Akloisbissle;

public sealed class AKBResultSink<T> 
    : AKBBaseResultSink<T>
    , IAKBResultSink<T> {
    public AKBResultSink(string name) : base(name) { }

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    IDisposable IAKBResultSink<T>.ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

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
