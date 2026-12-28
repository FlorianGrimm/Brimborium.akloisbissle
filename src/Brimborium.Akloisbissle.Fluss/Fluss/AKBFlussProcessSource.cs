namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// /
/// </summary>
/// <typeparam name="TValue">Value</typeparam>
public class AKBFlussProcessSource<TValue>
    : AKBFlussProcess
    , IAKBFlussProcessSource<TValue>
    , IAKBFlussProcess<TValue> {
    protected ImmutableArray<IAKBFlussConnection<TValue>> ListTarget;

    /// <summary>
    /// /
    /// </summary>
    /// <param name="name"></param>
    /// <param name="blockLogger"></param>
    /// <param name="lockDone"></param>
    public AKBFlussProcessSource(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussExecutionDone? lockDone
        ) : base(name, blockLogger, lockDone) {
        this.ListTarget = ImmutableArray<IAKBFlussConnection<TValue>>.Empty;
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
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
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
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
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
        using (var lockScope=this.LockDone.EnterLockScope(out _)) {
            taskCompleting = this.LockDone.EnableCompleting();
            if (lockScope.NeedsProcessDone()) {
                lockScope.SetProcessDoneTask(
                    ()=> this.ProcessDoneAsyncAlreadyLocked(executionContext, cancellation));
                return;
            }
        }
        await taskCompleting.ConfigureAwait(false);
        using (this.LockDone.EnterLockScope(out var _)) {
            await this.ProcessDoneAsyncAlreadyLocked(executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessDoneAsyncAlreadyLocked(AKBExecutionContext executionContext, CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
                        continue;
                    }
                }
            }
            await target.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
        }
    }


    /// <inheritdoc/>
    public async Task ProcessFinishAsync(CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out var isDone)) {
            await this.ProcessFinishAsyncAlreadyLocked(cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task ProcessFinishAsyncAlreadyLocked(CancellationToken cancellation) {
        var listTarget = this.ListTarget;
        foreach (var target in listTarget) {
            if (target is IAKBFlussProcess process) {
                if (process.GetIsDone()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this.ListTarget = this.ListTarget.Remove(target);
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
            this.ListTarget = this.ListTarget.Add(result);
            if (next is IAKBFlussProcessTarget { } processTarget) {
                processTarget.AddIncomingConnection(result);
            }
            return result;
        }
    }

    public bool HasOutgoingConnection() => false == this.ListTarget.IsEmpty;
}
