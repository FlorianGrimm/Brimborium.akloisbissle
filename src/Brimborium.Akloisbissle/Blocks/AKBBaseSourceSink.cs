namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Implements a base class for result sinks that can process values, errors, and completion signals, and manage connections to next parameter sources.
/// </summary>
/// <typeparam name="TIn">The type of the input values.</typeparam>
/// <typeparam name="TOut">The type of the output values.</typeparam>
public abstract class AKBBaseSourceSink<TIn, TOut>
    : AKBBaseConnectionPoint<TOut>
    , IAKBResultSink<TOut>
    , IAKBParameterSourceProcess<TIn>
    , IAKBParameterSource<TIn> {
    protected readonly SemaphoreSlim _ExecuteLock;
    protected readonly int _ExecuteLockCount;
    private readonly SemaphoreSlim _ExclusiveValueLock = new(1, 1);
    private readonly bool _ErrorAlsoDone;

    /// <summary>
    /// Gets or sets the connection used by the source or sink.
    /// </summary>
    protected AKBConnection<TIn>? _Connection;

    protected AKBBaseSourceSink(
        string name,
        AKBBaseOptions? options = default
        ) : base(name) {
        (this._ErrorAlsoDone, this._ExecuteLockCount, this._ExecuteLock) = AKBBaseOptions.ExtractValues(options);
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
        cancellation.ThrowIfCancellationRequested();

        Exception? failure = null;
        try {
            await this._ExecuteLock.WaitAsync(cancellation).ConfigureAwait(false);
            try {
                await this.ProcessValueInner(value, executionContext, cancellation).ConfigureAwait(false);
            } catch (Exception error) {
                failure = error;
            }
        } finally {
            this._ExecuteLock.Release();
        }
        if (failure is { }) {
            await this.ProcessError(failure, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected abstract Task ProcessValueInner(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        cancellation.ThrowIfCancellationRequested();
        await this._ExecuteLock.WaitAsync(cancellation).ConfigureAwait(false);
        try {
            await this.ProcessErrorInner(error, executionContext, cancellation);
        } finally {
            this._ExecuteLock.Release();
        }
        if ((this._ErrorAlsoDone) || (error is AKBStopException)) {
            await this.ProcessDone(force: true, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected virtual Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.ProcessDoneInner(force, executionContext, CancellationToken.None).ConfigureAwait(false);
    }

    protected virtual Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<TOut> nextParameterSource) => this.HandleConnectTo(new AKBConnection<TOut>(this, nextParameterSource));
}
