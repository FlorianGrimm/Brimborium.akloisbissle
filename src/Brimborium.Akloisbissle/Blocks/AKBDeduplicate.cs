namespace Brimborium.Akloisbissle.Blocks;

public sealed class AKBDeduplicateOptions : AKBBaseOptions {
    public int ChannelSize { get; set; } = -1;
    public int CancelDelayMS { get; set; } = 100;
}

public sealed class AKBDeduplicate<TItem, TKey>
    : AKBBaseParameterSource<TItem>
    , IDisposable
    where TKey : notnull {
    private readonly CancellationTokenSource _CancellationTokenSource = new();
    private readonly Func<TItem, TKey> _FnGetKey;
    private readonly Channel<AKBDeduplicateItem<TItem, TKey>> _Channel;
    private readonly TimeProvider _TimeProvider;
    private readonly int _CancelDelayMS;
    private readonly ChannelWriter<AKBDeduplicateItem<TItem, TKey>> _ChannelWriter;
    private readonly System.Threading.Lock _LockListStatus = new();

    /// <summary>
    /// ListStatus
    /// </summary>
    /// <remarks>
    /// <code>
    /// [i].Enter<=[i+1].Enter
    /// [i].Enter<=[i].Start<=[i].Finish
    /// if [i].Start.HasValue && [i+1].Start.HasValue then [i].Start<=[i+1].Start
    /// if [i].Finish.HasValue && [i+1].Start.HasValue then [i].Finish<=[i+1].Start
    /// </code>
    /// </remarks>
    private readonly List<AKBDeduplicateStatus<TKey>> _ListStatus = new();
    private readonly EqualityComparer<TKey> _KeyComparer;
    public readonly AKBResultSink<TItem> NextHandle;
    public readonly AKBResultSink<TItem> NextSuperseded;
    public readonly AKBResultSink<List<AKBDeduplicateStatus<TKey>>> NextStatus;

    public AKBDeduplicate(
        string name,
        Func<TItem, TKey> fnGetKey,
        AKBDeduplicateOptions? options = default,
        Channel<AKBDeduplicateItem<TItem, TKey>>? channel = default,
        System.TimeProvider? timeProvider = default
        ) : base(name, options) {
        options ??= new();
        this._FnGetKey = fnGetKey;
        this._Channel = channel ?? CreateChannel(options.ChannelSize);
        this._TimeProvider = timeProvider ?? System.TimeProvider.System;
        this._CancelDelayMS = options.CancelDelayMS;
        this._ChannelWriter = this._Channel.Writer;
        this._KeyComparer = EqualityComparer<TKey>.Default;

        this.NextHandle = new($"{name}.{nameof(NextHandle)}");
        this.NextSuperseded = new($"{name}.{nameof(NextSuperseded)}");
        this.NextStatus = new($"{name}.{nameof(NextStatus)}");
    }

    private static Channel<AKBDeduplicateItem<TItem, TKey>> CreateChannel(int channelSize) {
        if (channelSize < 0) {
            return Channel.CreateUnbounded<AKBDeduplicateItem<TItem, TKey>>();
        } else {
            return Channel.CreateBounded<AKBDeduplicateItem<TItem, TKey>>(channelSize);
        }
    }

    /// <inheritdoc />
    protected override async Task ProcessValueInner(TItem value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var utcNow = this._TimeProvider.GetUtcNow();
        var key = this._FnGetKey(value);
        AKBDeduplicateStatus<TKey> status = new(key, utcNow);
        var item = new AKBDeduplicateItem<TItem, TKey>(
            status, key, value, executionContext, cancellation);
        using (this._LockListStatus.EnterScope()) {
            this._ListStatus.Add(status);
        }
        await this._ChannelWriter.WriteAsync(item, cancellation).ConfigureAwait(false);

        await this.SendNextStatus(item.ExecutionContext, item.Cancellation).ConfigureAwait(false);

        if (!this._IsExecuteLoopRunning) {
            using (this._Lock.EnterScope()) {
                if (!this._IsExecuteLoopRunning) {
                    this._IsExecuteLoopRunning = true;
                    this._TaskExecuteValue = this.ExecuteValue(this._CancellationTokenSource.Token);
                }
            }
        }
    }

    override protected async Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextHandle.NextError(error, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        this._ChannelWriter.Complete();
        if (force && this._IsExecuteLoopRunning) {
            this._CancellationTokenSource.CancelAfter(this._CancelDelayMS);
        }
        await this._TaskExecuteValue.ConfigureAwait(false);
        await this.NextHandle.NextDone(force, executionContext, cancellation).ConfigureAwait(false);
        await this.NextSuperseded.NextDone(force, executionContext, cancellation).ConfigureAwait(false);
    }

    private readonly System.Threading.Lock _Lock = new();
    private bool _IsExecuteLoopRunning;
    private Task _TaskExecuteValue = Task.CompletedTask;
    private async Task ExecuteValue(CancellationToken cancellation) {
        try {
            var channelReader = this._Channel.Reader;
            while (false == cancellation.IsCancellationRequested) {
                {
                    if (channelReader.TryRead(out var item)) {
                        try {
                            using (this._LockListStatus.EnterScope()) {
                                var itemEnter = item.Status.Enter;
                                var itemStart = this._TimeProvider.GetUtcNow();
                                foreach (var itemStatus in this._ListStatus) {
                                    if (itemStatus.Status is AKBDeduplicateItemMode.Waiting or AKBDeduplicateItemMode.Running) {
                                        break;
                                    }
                                    if (itemStatus.Start is { } itemStatusStart
                                        && itemStatus.Finish is { } itemStatusFinish
                                        && itemEnter <= itemStatusStart
                                        ) {
                                        // Timeline
                                        // ----------------------------------------------------->
                                        //      w     r      d
                                        //      | --- | ---- | ----
                                        //         w        r        d
                                        //         | ------ | ------ | ----
                                        //                              w        r        d
                                        //                              | ------ | ------ | ---
                                        if (itemStatus.Enter <= itemEnter
                                            && itemEnter <= itemStatusStart
                                            && itemEnter <= itemStatusFinish) {
                                            if (this._KeyComparer.Equals(item.Key, itemStatus.Key)) {
                                                // superseded
                                                item.Status.Start = itemStart;
                                                item.Status.Finish = itemStart;
                                                item.Status.Status = AKBDeduplicateItemMode.Superseded;
                                                break;
                                            }
                                        } else {
                                            break;
                                        }
                                    }
                                }
                                if (item.Status.Status == AKBDeduplicateItemMode.Waiting) {
                                    item.Status.Start = itemStart;
                                    item.Status.Status = AKBDeduplicateItemMode.Running;
                                }
                            }
                            
                            await this.SendNextStatus(item.ExecutionContext, item.Cancellation).ConfigureAwait(false);

                            if (item.Status.Status == AKBDeduplicateItemMode.Running) {
                                await this.NextHandle.NextValue(item.Value, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                                using (this._LockListStatus.EnterScope()) {
                                    item.Status.Finish = this._TimeProvider.GetUtcNow();
                                    item.Status.Status = AKBDeduplicateItemMode.Finished;
                                }
                            } else if (item.Status.Status == AKBDeduplicateItemMode.Superseded) {
                                await this.NextSuperseded.NextValue(item.Value, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                            }

                            await this.SendNextStatus(item.ExecutionContext, item.Cancellation).ConfigureAwait(false);

                        } catch (System.Exception error) {
                            using (this._LockListStatus.EnterScope()) {
                                item.Status.Finish = this._TimeProvider.GetUtcNow();
                                item.Status.Status = AKBDeduplicateItemMode.Failed;
                            }

                            await this.NextHandle.NextError(error, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                            await this.NextSuperseded.NextError(error, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                        }
                        continue;
                    }
                }
                {
                    using (this._LockListStatus.EnterScope()) {
                        if (0 < this._ListStatus.Count) {
                            var limit = this._TimeProvider.GetUtcNow().AddMinutes(-5);
                            while (0 < this._ListStatus.Count) {
                                var item = this._ListStatus[0];
                                if (item.Status is AKBDeduplicateItemMode.Finished or AKBDeduplicateItemMode.Failed or AKBDeduplicateItemMode.Superseded
                                    && item.Finish is { } finish && limit < finish) {
                                    this._ListStatus.RemoveAt(0);
                                    continue;
                                } else {
                                    break;
                                }
                            }
                        }
                    }
                }
                if (await channelReader.WaitToReadAsync(cancellation).ConfigureAwait(false)) {
                    continue;
                } else {
                    break;
                }
            }
        } finally {
            this._IsExecuteLoopRunning = false;
        }
    }

    private async Task SendNextStatus(AKBExecutionContext executionContext, CancellationToken cancellation) {
        var isNextStatusConnected = this.NextStatus.GetResultSinkIsConnected();
        if (isNextStatusConnected) {
            List<AKBDeduplicateStatus<TKey>> nextListStatus;
            using (this._LockListStatus.EnterScope()) {
                nextListStatus = new(this._ListStatus);
            }
            await this.NextStatus.NextValue(nextListStatus, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public List<AKBDeduplicateStatus<TKey>> GetListStatus() {
        List<AKBDeduplicateStatus<TKey>> nextListStatus;
        using (this._LockListStatus.EnterScope()) {
            nextListStatus = new(this._ListStatus);
        }
        return nextListStatus;
    }

    public void Dispose() {
        this._CancellationTokenSource.Dispose();
    }
}

public enum AKBDeduplicateItemMode {
    Waiting,
    Running,
    Finished,
    Failed,
    Superseded
}

public sealed class AKBDeduplicateStatus<TKey>
    where TKey : notnull {
    private DateTimeOffset? _Start;
    private DateTimeOffset? _Finish;

    public AKBDeduplicateStatus(
        TKey key,
        DateTimeOffset enter
        ) {
        this.Enter = enter;
        this.Key = key;
    }
    public TKey Key { get; }

    public DateTimeOffset Enter { get; }

    public DateTimeOffset? Start {
        get => this._Start;
        set {
            if (value is { } v) {
                if (!(this.Enter <= v)) {
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Enter must be before Start.");
                }
                if (this._Finish is { } f) {
                    if (!(v <= f)) {
                        throw new ArgumentOutOfRangeException(nameof(value), value, "Start must be greater than or equal to Enter");
                    }
                }
            }
            this._Start = value;
        }
    }

    public DateTimeOffset? Finish {
        get => this._Finish;
        set {
            if (value is { } v) {
                if (!(this.Enter <= v)) {
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Enter must be before Finish.");
                }
                if (this.Start is { } s) {
                    if (!(s <= v)) {
                        throw new ArgumentOutOfRangeException(nameof(value), value, "Start must be greater than or equal to Enter");
                    }
                }
            }
            this._Finish = value;
        }
    }
    public AKBDeduplicateItemMode Status { get; set; } = AKBDeduplicateItemMode.Waiting;
};


public sealed record class AKBDeduplicateItem<TItem, TKey>(
    AKBDeduplicateStatus<TKey> Status,
    TKey Key,
    TItem Value,
    AKBExecutionContext ExecutionContext,
    CancellationToken Cancellation)
    where TKey : notnull;