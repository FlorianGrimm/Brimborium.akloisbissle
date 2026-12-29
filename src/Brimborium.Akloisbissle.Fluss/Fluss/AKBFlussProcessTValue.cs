namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Connection target - allows target for incoming connection
/// </summary>
/// <typeparam name="TValue"></typeparam>
public abstract class AKBFlussProcess<TValue>
    : AKBFlussProcess
    , IAKBFlussProcess<TValue>
    , IAKBFlussProcessTarget {

    private ImmutableArray<IAKBConnection> _ListIncomingConnection = ImmutableArray<IAKBConnection>.Empty;

    public AKBFlussProcess(
        string name,
        AKBBlockLogger blockLogger
        ) : base(name, blockLogger, default) {
    }

    public bool HasIncomingConnection() {
        if (this._ListIncomingConnection.IsEmpty) {
            return false;
        } else {
            var listIncomingConnection = this._ListIncomingConnection;
            foreach (var item in listIncomingConnection) {
                if (item.ProcessMode.IsCompletedOrFinished()) {
                    using (this.LockDone.Lock.EnterScope()) {
                        this._ListIncomingConnection = this._ListIncomingConnection.Remove(item);
                    }
                } else {
                    return true;
                }
            }
            return true;
        }
    }

    public void AddIncomingConnection(IAKBConnection incomingConnection) {
        using (this.LockDone.Lock.EnterScope()) {
            this._ListIncomingConnection = this._ListIncomingConnection.Add(incomingConnection);
        }
    }

    public void RemoveIncomingConnection(IAKBConnection incomingConnection) {
        using (this.LockDone.Lock.EnterScope()) {
            this._ListIncomingConnection = this._ListIncomingConnection.Remove(incomingConnection);
        }
    }

    public virtual async Task ProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out var processMode)) {
            if (processMode == AKBFlussProcessMode.Completed) { throw new AKBAlreadyDoneException(); }

            await this.HandleProcessValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public abstract Task HandleProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation);


    public virtual async Task ProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        using (this.LockDone.EnterLockScope(out var processMode)) {
            if (processMode == AKBFlussProcessMode.Completed) { throw new AKBAlreadyDoneException(); }

            await this.HandleProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public abstract Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    public virtual async Task ProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        Task taskCompleting;
        using (var lockScope = this.LockDone.EnterLockScope(out _)) {
            taskCompleting = this.LockDone.EnableCompleting();
            if (lockScope.NeedsProcessDone()) {
                lockScope.SetProcessDoneTask(
                    () => this.HandleProcessDoneAsync(executionContext, cancellation));
            }
        }
        await taskCompleting.ConfigureAwait(false);
        await this.HandleProcessFinishAsync(cancellation).ConfigureAwait(false);
    }

    public abstract Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation);

    public virtual async Task ProcessFinishAsync(CancellationToken cancellation) {
        if (this.LockDone.SetFinished()) {
            using (this.LockDone) {
                await this.HandleProcessFinishAsync(cancellation);
            }
        }
    }

    public abstract Task HandleProcessFinishAsync(CancellationToken cancellation);
}
