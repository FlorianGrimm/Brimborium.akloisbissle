namespace Brimborium.Akloisbissle;

public class AKBResultSink<T> : AKBBaseResultSink<T>, IAKBResultSink<T> {
    public AKBResultSink(string name) : base(name) { }

    /// <inheritdoc />
    public bool GetIsConnected() => this.IsDone;

    /// <inheritdoc />
    public virtual Task NextValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));
}
