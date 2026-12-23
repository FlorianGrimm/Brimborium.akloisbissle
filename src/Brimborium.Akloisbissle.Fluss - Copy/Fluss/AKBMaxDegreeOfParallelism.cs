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
    public readonly int ValueDOP;

    /// <summary>
    /// Gets the semaphore used to enforce the limit, or <see langword="null"/>
    /// when the limit is disabled.
    /// </summary>
    public readonly System.Threading.SemaphoreSlim? LockValue;

    public readonly System.Threading.SemaphoreSlim? LockDone;

    /// <summary>
    /// Initializes a limiter with the specified maximum degree of parallelism.
    /// </summary>
    /// <param name="value">
    /// The maximum number of concurrent operations; values less than or equal to
    /// zero disable the limit.
    /// </param>
    public AKBMaxDegreeOfParallelism(int value) {
        this.ValueDOP = value;
        if (value <= 0) {
            this.LockValue = null;
            this.LockDone = null;
        } else {
            this.LockValue = new(value, value);
            this.LockDone = new(1, 1);
        }
    }

    public AKBMaxDegreeOfParallelism(
            int valueDOP,
            System.Threading.SemaphoreSlim? lockValue,
            System.Threading.SemaphoreSlim? lockDone
        ) {
        this.ValueDOP = valueDOP;
        this.LockValue = lockValue;
        this.LockDone = lockDone;
    }

    /// <summary>
    /// Waits for permission to perform one operation.
    /// </summary>
    /// <param name="cancellation">A token used to cancel the wait.</param>
    /// <returns>A task that completes when permission is granted or the limit is disabled.</returns>
    /// <exception cref="OperationCanceledException">The wait was canceled.</exception>
    public async Task<AKBMaxDegreeOfParallelismOneValue> WaitValueAsync(CancellationToken cancellation) {
        if (this.LockValue is { } lockValue
            && this.LockDone is { } lockDone) {
            await lockDone.WaitAsync(cancellation).ConfigureAwait(false);
            try {
                await lockValue.WaitAsync(cancellation).ConfigureAwait(false);
            } finally {
                lockDone.Release();
            }
            return new AKBMaxDegreeOfParallelismOneValue(lockValue);
        } else {
            return new AKBMaxDegreeOfParallelismOneValue(default);
        }
    }

    /// <summary>
    /// Releases the permission held for one operation.
    /// </summary>
    /// <remarks>
    /// Call this after a successful <see cref="WaitValueAsync"/> when the operation is done.
    /// </remarks>
    public void ReleaseValue() {
        if (this.LockValue is { } lockValue) {
            lockValue.Release();
        }
    }

    public async Task<AKBMaxDegreeOfParallelismConnectOrDone> WaitConnectOrDoneAsync(CancellationToken cancellation) {
        if (this.LockDone is { } lockDone) {
            await lockDone.WaitAsync(cancellation).ConfigureAwait(false);
            return new(lockDone);
        } else {
            return new(default);
        }
    }

    /// <summary>
    /// Waits until all permits are available, preventing limited operations from proceeding.
    /// </summary>
    /// <param name="cancellation">A token used to cancel the wait.</param>
    /// <returns>A task that completes when all permits have been acquired or the limit is disabled.</returns>
    /// <remarks>
    /// If canceled while waiting, any permits acquired by this call are released before the
    /// cancellation is propagated. After this method completes, call <see cref="ReleaseValueAndDone"/>
    /// to make the permits available again.
    /// </remarks>
    /// <exception cref="OperationCanceledException">The wait was canceled.</exception>
    public async Task<AKBMaxDegreeOfParallelismAllValue> WaitAllValueAsync(CancellationToken cancellation) {
        var valueDOP = this.ValueDOP;
        if (this.LockValue is { } lockValue
            && 0 < valueDOP) {
            int cntWait = 0;
            try {
                for (int idx = 0; idx < this.ValueDOP; idx++) {
                    await lockValue.WaitAsync(cancellation);
                    cntWait++;
                }
                return new AKBMaxDegreeOfParallelismAllValue(valueDOP, lockValue);
            } catch {
                if (0 < cntWait) {
                    for (int i = 0; i < cntWait; i++) {
                        lockValue.Release();
                    }
                }
                throw;
            }
        } else {
            return new AKBMaxDegreeOfParallelismAllValue(0, default);
        }
    }

    /// <summary>
    /// Releases all permits acquired by a completed <see cref="WaitAllValueAsync"/> call.
    /// </summary>
    public void ReleaseValueAndDone() {
        var valueDOP = this.ValueDOP;
        if (this.LockValue is { } lockValue
            && this.LockDone is { } lockDone
            && 0 < valueDOP) {
            for (int i = 0; i < valueDOP; i++) {
                lockValue.Release();
            }
        }
    }

    public static void Dispose(ref AKBMaxDegreeOfParallelism instance) {
        using (var v = instance.LockValue) {
            using (var d = instance.LockDone) {
                instance = new(0, default, default);
            }
        }
    }
}

public record struct AKBMaxDegreeOfParallelismConnectOrDone(
    System.Threading.SemaphoreSlim? LockDone
    ) : IDisposable {

    public void Dispose() {
        if (this.LockDone is { } lockDone) {
            lockDone.Release();
        }
    }
}

public record struct AKBMaxDegreeOfParallelismOneValue(
    System.Threading.SemaphoreSlim? LockValue
    ) : IDisposable {
    public void Dispose() {
        if (this.LockValue is { } lockValue) {
            lockValue.Release();
        }
    }
}

public record struct AKBMaxDegreeOfParallelismAllValue(
    int ValueDOP,
    System.Threading.SemaphoreSlim? LockValue
    ) : IDisposable {
    public void Dispose() {
        var valueDOP = this.ValueDOP;
        if (this.LockValue is { } lockValue
            && 0 < valueDOP) {
            for (int i = 0; i < valueDOP; i++) {
                lockValue.Release();
            }
        }
    }
}
//