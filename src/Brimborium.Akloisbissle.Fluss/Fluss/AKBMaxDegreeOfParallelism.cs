namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Provides an optional semaphore-based limit on concurrent operations.
/// A value less than or equal to zero disables the limit.
/// </summary>
/// <remarks>
/// Copies of this struct share the same semaphore when the limit is enabled.
/// </remarks>
public readonly struct AKBMaxDegreeOfParallelism {
    /// <summary>
    /// Gets the configured maximum degree of parallelism.
    /// Values less than or equal to zero indicate that no limit is applied.
    /// </summary>
    public readonly int Value;

    /// <summary>
    /// Gets the semaphore used to enforce the limit, or <see langword="null"/>
    /// when the limit is disabled.
    /// </summary>
    public readonly System.Threading.SemaphoreSlim? Lock;

    /// <summary>
    /// Initializes a limiter with the specified maximum degree of parallelism.
    /// </summary>
    /// <param name="value">
    /// The maximum number of concurrent operations; values less than or equal to
    /// zero disable the limit.
    /// </param>
    public AKBMaxDegreeOfParallelism(int value) {
        this.Value = value;
        if (value <= 0) {
            this.Lock = null;
        } else {
            this.Lock = new System.Threading.SemaphoreSlim(value, value);
        }
    }

    /// <summary>
    /// Waits for permission to perform one operation.
    /// </summary>
    /// <param name="cancellation">A token used to cancel the wait.</param>
    /// <returns>A task that completes when permission is granted or the limit is disabled.</returns>
    /// <exception cref="OperationCanceledException">The wait was canceled.</exception>
    public Task WaitValueAsync(CancellationToken cancellation) {
        if (this.Lock is { } lockObj) {
            return lockObj.WaitAsync(cancellation);
        } else {
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Releases the permission held for one operation.
    /// </summary>
    /// <remarks>
    /// Call this after a successful <see cref="WaitValueAsync"/> when the operation is done.
    /// </remarks>
    public void ReleaseValue() {
        if (this.Lock is { } lockObj) {
            lockObj.Release();
        }
    }

    /// <summary>
    /// Waits until all permits are available, preventing limited operations from proceeding.
    /// </summary>
    /// <param name="cancellation">A token used to cancel the wait.</param>
    /// <returns>A task that completes when all permits have been acquired or the limit is disabled.</returns>
    /// <remarks>
    /// If canceled while waiting, any permits acquired by this call are released before the
    /// cancellation is propagated. After this method completes, call <see cref="ReleaseDone"/>
    /// to make the permits available again.
    /// </remarks>
    /// <exception cref="OperationCanceledException">The wait was canceled.</exception>
    public async Task WaitDoneAsync(CancellationToken cancellation) {
        if (this.Lock is { } lockObj) {
            int cntWait = 0;
            try {
                for (int idx = 0; idx < this.Value; idx++) {
                    await lockObj.WaitAsync(cancellation);
                    cntWait++;
                }
            } catch (System.Exception error) {
                if (0 < cntWait) {
                    for (int i = 0; i < cntWait; i++) {
                        lockObj.Release();
                    }
                }
                throw;
            }
        }
    }

    /// <summary>
    /// Releases all permits acquired by a completed <see cref="WaitDoneAsync"/> call.
    /// </summary>
    public void ReleaseDone() {
        if (this.Lock is { } lockObj) {
            for (int i = 0; i < this.Value; i++) {
                lockObj.Release();
            }
        }
    }
}
