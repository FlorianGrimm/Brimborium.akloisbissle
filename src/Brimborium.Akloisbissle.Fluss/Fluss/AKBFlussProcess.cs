namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussProcess
    : IAKBFlussProcess {
    protected AKBFlussExecutionDone LockDone;
    protected AKBBlockLogger BlockLogger;

    protected AKBFlussProcess(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussExecutionDone? lockDone
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
        this.LockDone = lockDone ?? new();
    }

    public string Name { get; }

    public bool GetIsDone() => this.LockDone.ProcessMode == AKBFlussProcessMode.Completed;

    public AKBFlussProcessMode ProcessMode => this.LockDone.ProcessMode;
}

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
                if (item.GetIsDone()) {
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

            if (this.HasIncomingConnection()) {
                // skip
            } else {
                await this.HandleProcessValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
            }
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

/// <summary>
/// /
/// </summary>
/// <typeparam name="TIn"></typeparam>
/// <typeparam name="TOut"></typeparam>
public abstract class AKBFlussProcess<TIn, TOut>
    : AKBFlussProcess<TIn> {
    public readonly AKBFlussProcessSource<TOut> Next;

    /// <summary>
    /// /
    /// </summary>
    /// <param name="name"></param>
    /// <param name="blockLogger"></param>
    public AKBFlussProcess(
        string name,
        AKBBlockLogger blockLogger
        ) : base(name, blockLogger) {
        this.Next = new($"{name}.{nameof(Next)}", blockLogger, null);
    }

    public override Task HandleProcessValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
    }

    public override Task HandleProcessFinishAsync(CancellationToken cancellation) {
        return Task.CompletedTask;
    }
}

/// <summary>
/// /
/// </summary>
/// <typeparam name="TIn"></typeparam>
/// <typeparam name="TOut"></typeparam>
public sealed class AKBFlussProcessFunc<TIn, TOut>
    : AKBFlussProcess<TIn> {
    public readonly AKBFlussProcessSource<TOut> Next;
    private readonly Func<IAKBFlussProcess<TOut>, TIn, AKBExecutionContext, CancellationToken, Task> _OnValue;
    private readonly Func<IAKBFlussProcess<TOut>, Exception, AKBExecutionContext, CancellationToken, Task>? _OnError;
    private readonly Func<IAKBFlussProcess<TOut>, AKBExecutionContext, CancellationToken, Task>? _OnDone;
    private readonly Func<IAKBFlussProcess<TOut>, CancellationToken, Task>? _OnFinish;

    public AKBFlussProcessFunc(
        string name,
        AKBBlockLogger blockLogger,
        Func<IAKBFlussProcess<TOut> /*next*/, TIn /*value*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/> onValue,
        Func<IAKBFlussProcess<TOut> /*next*/, Exception /*error*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onError,
        Func<IAKBFlussProcess<TOut> /*next*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onDone,
        Func<IAKBFlussProcess<TOut> /*next*/, CancellationToken /*cancellation*/, Task /*async result*/>? onFinish
        ) : base(name, blockLogger) {
        this.Next = new($"{name}.{nameof(Next)}", blockLogger, null);
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
        this._OnFinish = onFinish;
    }

    public override async Task HandleProcessValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._OnValue(this.Next, value, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnError is { } onNextError) {
            await onNextError(this.Next, error, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.Next.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnDone is { } onDone) {
            await onDone(this.Next, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.Next.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessFinishAsync(CancellationToken cancellation) {
        if (this._OnFinish is { } onFinish) {
            await onFinish(this.Next, cancellation).ConfigureAwait(false);
        }
    }
}


