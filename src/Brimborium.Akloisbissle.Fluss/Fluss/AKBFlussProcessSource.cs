namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// AKBFlussProcess with a list of outgoing connections.
/// </summary>
/// <typeparam name="TValue">Value</typeparam>
public class AKBFlussProcessSource<TValue>
    : AKBFlussProcess
    , IAKBFlussProcessSource<TValue>
    , IAKBFlussProcess<TValue> {
    protected ImmutableArray<IAKBFlussConnection<TValue>> ListOutgoingConnection;

    /// <summary>
    /// /
    /// </summary>
    /// <param name="name"></param>
    /// <param name="blockLogger"></param>
    /// <param name="lockDone"></param>
    public AKBFlussProcessSource(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussExecutionControlling? lockDone
        ) : base(name, blockLogger, lockDone) {
        this.ListOutgoingConnection = ImmutableArray<IAKBFlussConnection<TValue>>.Empty;
        this.LockDone = lockDone ?? new();
    }

    /// <inheritdoc/>
    public async Task ProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out var processMode)) {
            processMode.ThowIfNotRunning();

            await this.ProcessValueAsyncAlreadyLocked(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessValueAsyncAlreadyLocked(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListOutgoingConnection;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.ProcessMode.IsCompletedOrFinished()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListOutgoingConnection = this.ListOutgoingConnection.Remove(target);
                        continue;
                    }
                }
            }
            await target.ProcessValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out var processMode)) {
            if (processMode.IsCompletedOrFinished()) {
                return;
            }

            {
                await this.ProcessErrorAsyncAlreadyLocked(error, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }

    /// <inheritdoc/>
    public async Task ProcessErrorAsyncAlreadyLocked(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListOutgoingConnection;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.ProcessMode.IsCompletedOrFinished()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListOutgoingConnection = this.ListOutgoingConnection.Remove(target);
                        continue;
                    }
                }
            }
            await this.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        Task taskCompleting;
        using (var lockScope = this.LockDone.EnterLockScope(out _)) {
            taskCompleting = this.LockDone.EnableCompleting();
            if (lockScope.NeedsProcessDone()) {
                lockScope.SetProcessDoneTask(
                    () => this.ProcessDoneAsyncAlreadyLocked(executionContext, cancellation));
            }
        }
        await taskCompleting.ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ProcessDoneAsyncAlreadyLocked(AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListOutgoingConnection;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.ProcessMode.IsCompletedOrFinished()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListOutgoingConnection = this.ListOutgoingConnection.Remove(target);
                        continue;
                    }
                }
            }
            await target.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
        }
    }


    /// <inheritdoc/>
    public async Task ProcessFinishAsync(CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out _)) {
            await this.ProcessFinishAsyncAlreadyLocked(cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessFinishAsyncAlreadyLocked(CancellationToken cancellation) {
        var listTarget = this.ListOutgoingConnection;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.ProcessMode.IsCompletedOrFinished()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListOutgoingConnection = this.ListOutgoingConnection.Remove(target);
                        continue;
                    }
                }
            }
            await this.ProcessFinishAsync(cancellation).ConfigureAwait(false);
        }
    }

    public IAKBFlussConnection<TValue> Connect(IAKBFlussProcess<TValue> next) {
        using (this.LockDone.Lock.EnterScope()) {
            AKBFlussConnection<TValue> result = new(this, next);
            this.ListOutgoingConnection = this.ListOutgoingConnection.Add(result);
            if (next is IAKBFlussProcessTarget { } processTarget) {
                processTarget.AddIncomingConnection(result);
            }
            return result;
        }
    }

    public bool HasOutgoingConnection() {
        if (this.ListOutgoingConnection.IsEmpty) {
            return false;
        }
        {
            foreach (var connection in this.ListOutgoingConnection) {
                if (connection.ProcessMode.IsCompletedOrFinished()) {
                    continue;
                }
                return true;
            }
            return false;
        }
    }
}
