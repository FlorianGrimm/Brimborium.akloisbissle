namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Implements a base class for result sinks that can process values, errors, and completion signals, and manage connections to next parameter sources.
/// </summary>
/// <typeparam name="TIn">The type of the input values.</typeparam>
/// <typeparam name="TOut">The type of the output values.</typeparam>
public abstract class AKBBaseSourceSink<TIn, TOut>
    : AKBBaseNextConnectionPoint<TOut>
    , IAKBResultSink<TOut>
    , IAKBProcessBlock<TIn>
    , IAKBParameterSource<TIn> {
    protected readonly SemaphoreSlim? ExecuteLock;
    protected readonly int ExecuteLockCount;
    protected readonly bool ErrorAlsoDone;

    /// <summary>
    /// Gets or sets the connection used by the source or sink.
    /// </summary>
    protected AKBConnection<TIn>? _Connection;

    protected AKBBaseSourceSink(
        string name,
        AKBBaseOptions? options = default
        ) : base(name) {
        (this.ErrorAlsoDone, this.ExecuteLockCount, this.ExecuteLock) = AKBBaseOptions.ExtractValues(options);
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
        if (this.IsDone) {
            throw new AKBAlreadyDoneException();
        }
        Exception? failure = null;
        var executeLock = this.ExecuteLock;
        try {
            if (executeLock is { }) {
                await executeLock.WaitAsync(cancellation).ConfigureAwait(false);
            }
            try {
                await this.ProcessValueInner(value, executionContext, cancellation).ConfigureAwait(false);
            } catch (Exception error) {
                failure = error;
            }
        } finally {
            if (executeLock is { }) {
                executeLock.Release();
            }
        }
        if (failure is { }) {
            await this.ProcessError(failure, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected abstract Task ProcessValueInner(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        cancellation.ThrowIfCancellationRequested();
        var executeLock = this.ExecuteLock;
        if (executeLock is { }) {
            await executeLock.WaitAsync(cancellation).ConfigureAwait(false);
        }
        try {
            await this.ProcessErrorInner(error, executionContext, cancellation);
        } finally {
            if (executeLock is { }) {
                executeLock.Release();
            }
        }
        if ((this.ErrorAlsoDone) || (error is AKBStopException)) {
            await this.ProcessDone(force: true, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected virtual Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) { return; }
        var executeLock = this.ExecuteLock;
        var executeLockCount = this.ExecuteLockCount;
        if (executeLock is { } && 0 < executeLockCount) {
            for (int loop = 0; loop < executeLockCount; loop++) {
                await executeLock.WaitAsync(cancellation).ConfigureAwait(false);
            }
        }
        try {
            await this.ProcessDoneInner(force, executionContext, CancellationToken.None).ConfigureAwait(false);
        } finally {
            if (executeLock is { } && 0 < executeLockCount) {
                for (int loop = 0; loop < executeLockCount; loop++) {
                    executeLock.Release();
                }
            }
        }
    }

    protected virtual Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<TOut> nextParameterSource) => this.HandleConnectTo(new AKBConnection<TOut>(this, nextParameterSource));
}
