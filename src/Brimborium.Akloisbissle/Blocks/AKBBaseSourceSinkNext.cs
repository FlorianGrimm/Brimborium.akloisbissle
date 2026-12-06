namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Implements a base class for result sinks that can process values, errors, and completion signals, and manage connections to next parameter sources.
/// </summary>
/// <typeparam name="TIn">The type of the input values.</typeparam>
/// <typeparam name="TOut">The type of the output values.</typeparam>
public abstract class AKBBaseSourceSinkNext<TIn, TOut>
    : AKBBaseConnectionPoint<TOut>
    , IAKBResultSink<TOut>
    , IAKBResultSinkNext<TOut>
    , IAKBParameterSourceProcess<TIn>
    , IAKBParameterSource<TIn> {
    /// <summary>
    /// Gets or sets the connection used by the source or sink.
    /// </summary>
    protected readonly SemaphoreSlim _ExecuteLock;
    protected readonly int _ExecuteLockCount;
    protected AKBConnection<TIn>? _Connection;

    public AKBBaseSourceSinkNext(AKBBaseOptions? options, string name) : base(name) {
        (this._ExecuteLockCount, this._ExecuteLock) = AKBBaseOptions.CreateExecuteLock(options);
    }

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<TIn>.GetIsConnected(ref this._Connection);

    /// <inheritdoc />
    public void OnConnected(AKBConnection<TIn> connection) => AKBConnection<TIn>.HandleOnConnected(ref this._Connection, connection);

    /// <inheritdoc />
    public void OnDisconnected(AKBConnection<TIn> connection) => AKBConnection<TIn>.HandleOnDisconnected(ref this._Connection, connection);

    /// <inheritdoc />
    public virtual async Task ProcessValue(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        for (int i = 0; i < this._ExecuteLockCount; i++) {
            await this._ExecuteLock.WaitAsync(cancellation).ConfigureAwait(false);
        }
        try {
            await this.ProcessValueInner(value, executionContext, cancellation).ConfigureAwait(false);
        } finally {
            for (int i = 0; i < this._ExecuteLockCount; i++) {
                this._ExecuteLock.Release();
            }
        }
    }

    protected abstract Task ProcessValueInner(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._ExecuteLock.WaitAsync(cancellation).ConfigureAwait(false);
        try {
            await this.ProcessErrorInner(error, executionContext, cancellation).ConfigureAwait(false);
        } finally {
            this._ExecuteLock.Release();
        }
    }

    protected virtual Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._ExecuteLock.WaitAsync(cancellation).ConfigureAwait(false);
        try {
            await this.ProcessDoneInner(force, executionContext, cancellation).ConfigureAwait(false);
        } finally {
            this._ExecuteLock.Release();
        }
    }

    protected virtual Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<TOut> nextParameterSource) => this.HandleConnectTo(new AKBConnection<TOut>(this, nextParameterSource));

    /// <inheritdoc />
    public virtual Task NextValue(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteDone(force, executionContext, cancellation);
}
