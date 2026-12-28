namespace Brimborium.Akloisbissle.Fluss;


public sealed class AKBFlussPlug<TValue>
    : AKBFlussProcess
    , IAKBFlussProcess<TValue>
    , IAKBFlussProcessTarget {
    private AKBFlussProcessSource<TValue>? _Next;
    private readonly Func<IAKBFlussProcess<TValue>, TValue, AKBExecutionContext, CancellationToken, Task>? _OnValue;
    private readonly Func<IAKBFlussProcess<TValue>, Exception, AKBExecutionContext, CancellationToken, Task>? _OnError;
    private readonly Func<IAKBFlussProcess<TValue>, AKBExecutionContext, CancellationToken, Task>? _OnDone;
    private readonly Func<IAKBFlussProcess<TValue>, CancellationToken, Task>? _OnFinish;

    public AKBFlussProcessSource<TValue> Next => this.GetNext() ?? throw new AKBAlreadyDoneException();

    public AKBFlussPlug(
        string name,
        AKBBlockLogger blockLogger,
        Func<IAKBFlussProcess<TValue> /*next*/, TValue /*value*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onValue,
        Func<IAKBFlussProcess<TValue> /*next*/, Exception /*error*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onError,
        Func<IAKBFlussProcess<TValue> /*next*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onDone,
        Func<IAKBFlussProcess<TValue> /*next*/, CancellationToken /*cancellation*/, Task /*async result*/>? onFinish
        ) : base(name, blockLogger, default) {
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
        this._OnFinish = onFinish;
    }

    public async Task ProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._Next is { } next) {
            using (this.LockDone.EnterLockScope(out var processMode)) {
                processMode.ThowIfNotRunning();

                if (this._OnValue is { } onValue) {
                    await onValue(next, value, executionContext, cancellation).ConfigureAwait(false);
                } else {
                    await next.ProcessValueAsyncAlreadyLocked(value, executionContext, cancellation).ConfigureAwait(false);
                }
            }
        }
    }

    public async Task ProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._Next is { } next) {
            using (this.LockDone.EnterLockScope(out var processMode)) {
                if (!processMode.IsRunningOrCompleting()) {
                    return;
                }

                if (this._OnError is { } onError) {
                    await onError(next, error, executionContext, cancellation).ConfigureAwait(false);
                } else {
                    await next.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
                }
            }
        }
    }

    public async Task ProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        Task completingTask;
        using (var lockScope = this.LockDone.EnterLockScope(out var processMode)) {
            completingTask = lockScope.EnableCompleting();
            if (lockScope.NeedsProcessDone()) {
                if (this._Next is { } next) {
                    if (this._OnDone is { } onDone) {
                        lockScope.SetProcessDoneTask(
                            () => onDone(next, executionContext, cancellation));
                    } else {
                        lockScope.SetProcessDoneTask(
                            () => next.ProcessDoneAsync(executionContext, cancellation));
                    }
                } else {
                    lockScope.SetProcessDoneTask(() => Task.CompletedTask);
                }
            }
        }
        await completingTask.ConfigureAwait(false);
        await this.ProcessFinishAsync(cancellation).ConfigureAwait(false);
    }

    public async Task ProcessFinishAsync(CancellationToken cancellation) {
        if (this.LockDone.SetFinished()) {
            if (this._Next is { } next) {
                using (var lockScope = this.LockDone.EnterLockScope(out var processMode)) {
                    if (this._OnFinish is { } onFinish) {
                        await onFinish(next, cancellation).ConfigureAwait(false);
                    }
                }
            }
        }
    }


    private AKBFlussProcessSource<TValue>? GetNext() {
        using (this.LockDone.Lock.EnterScope()) {
            if (this._Next is { } next) {
                return next;
            } else {
                return this._Next = new($"{this.Name}.Next", this.BlockLogger, null);
            }
            //if (this.LockDone.ProcessMode.IsRunning()) {
            //} else {
            //    return null;
            //}
        }

    }

    private ImmutableArray<IAKBConnection> _ListIncomingConnection = ImmutableArray<IAKBConnection>.Empty;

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
            return false;
        }
    }

    void IAKBFlussProcessTarget.AddIncomingConnection(IAKBConnection incomingConnection) {
        using (this.LockDone.Lock.EnterScope()) {
            this._ListIncomingConnection = this._ListIncomingConnection.Add(incomingConnection);
        }
    }

    void IAKBFlussProcessTarget.RemoveIncomingConnection(IAKBConnection incomingConnection) {
        using (this.LockDone.Lock.EnterScope()) {
            this._ListIncomingConnection = this._ListIncomingConnection.Remove(incomingConnection);
        }
    }
}
