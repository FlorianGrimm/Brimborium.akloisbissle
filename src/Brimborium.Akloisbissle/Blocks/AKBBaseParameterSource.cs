namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides a base implementation for parameter sources that process values, errors, and completion state.
/// </summary>
/// <typeparam name="T">The type of values processed by the parameter source.</typeparam>
public abstract class AKBBaseParameterSource<T>
    : AKBBaseNamedConnectionPoint
    , IAKBParameterSource<T> {
    protected readonly SemaphoreSlim? ExecuteLock;
    protected readonly int ExecuteLockCount;
    protected readonly bool ErrorAlsoDone;

    protected bool IsDone;

    protected AKBBaseParameterSource(
        string name,
        AKBBaseOptions? options
        ) : base(name) {
        (this.ErrorAlsoDone, this.ExecuteLockCount, this.ExecuteLock) = AKBBaseOptions.ExtractValues(options);
    }

    /// <inheritdoc/>
    public bool GetIsDone() => this.IsDone;

    private AKBConnection<T>? _Connection;
    void IAKBParameterSource<T>.OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);
    void IAKBParameterSource<T>.OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);
    bool IAKBParameterSource<T>.GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc/>
    public virtual async Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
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
                // await executionContext.LogProcessValue(value, this).ConfigureAwait(false);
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

    protected abstract Task ProcessValueInner(T value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <inheritdoc/>
    public virtual async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        cancellation.ThrowIfCancellationRequested();
        var executeLock = this.ExecuteLock;
        if (executeLock is { }) {
            await executeLock.WaitAsync(cancellation).ConfigureAwait(false);
        }
        try {
            await executionContext.LogProcessError(error, this).ConfigureAwait(false);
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

    protected abstract Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <inheritdoc/>
    public virtual async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) { return; }
        this.IsDone = true;

        var executeLock = this.ExecuteLock;
        var executeLockCount = this.ExecuteLockCount;
        if (executeLock is { }) {
            for (int loop = 0; loop < executeLockCount; loop++) {
                await executeLock.WaitAsync(cancellation).ConfigureAwait(false);
            }
        }
        try {
            await this.ProcessDoneInner(force, executionContext, CancellationToken.None).ConfigureAwait(false);
        } finally {
            if (executeLock is { }) {
                for (int loop = 0; loop < executeLockCount; loop++) {
                    executeLock.Release();
                }
            }
        }
    }

    protected abstract Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);
}
