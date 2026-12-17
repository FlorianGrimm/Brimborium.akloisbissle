namespace Brimborium.Akloisbissle.Blocks;

public sealed class AKBCronOptions : AKBBaseOptions {
    public TimeSpan MinimalWaitTime { get; set; } = TimeSpan.FromSeconds(30);
    public TimeSpan MaximalWaitTime { get; set; } = TimeSpan.FromDays(1);
}

public static class AKBCronOptionsExtension {
    extension(AKBCronOptions options) {
        public TimeSpan GetWaitTime(AKBCronWaitTime cronWaitTime, Func<AKBCronWaitTime, TimeSpan> fn) {
            var tsWait = fn(cronWaitTime);
            var minimalWaitTime = options.MinimalWaitTime;
            if (TimeSpan.Zero < minimalWaitTime && tsWait < minimalWaitTime) {
                return minimalWaitTime;
            }
            var maximalWaitTime = options.MaximalWaitTime;
            if (TimeSpan.Zero < maximalWaitTime && maximalWaitTime < tsWait) {
                return maximalWaitTime;
            }
            return tsWait;
        }
    }
}

public record class AKBCronEveryTimeSpan(
    TimeSpan EveryTS
    ) {
    public TimeSpan GetWaitTime(AKBCronWaitTime cronWaitTime) {
        var diff = cronWaitTime.Current.Subtract(cronWaitTime.Last);
        var ticks = this.EveryTS.Ticks;
        return new TimeSpan(ticks - (diff.Ticks % ticks));

    }
}

public record class AKBCronDailyAt(
    TimeSpan TimeOfDay
    ) {
    public TimeSpan GetWaitTime(AKBCronWaitTime cronWaitTime) {
        var currentTimeOfDay = cronWaitTime.Current.TimeOfDay;
        TimeSpan nextTimeSpan;
        if (currentTimeOfDay < this.TimeOfDay) {
            // TimeOfDay              | ------ 12:00
            // currentTimeOfDay --- 11:00
            nextTimeSpan = this.TimeOfDay;
        } else {
            // TimeOfDay            12:00 ------ |
            // currentTimeOfDay                13:00 -----
            nextTimeSpan = this.TimeOfDay.Add(TimeSpan.FromDays(1));
        }
        return nextTimeSpan.Subtract(currentTimeOfDay);
    }
}

public readonly record struct AKBCronWaitTime(
    DateTimeOffset Current,
    DateTimeOffset Last
    ) {
    public static AKBCronWaitTime Create()
        => new AKBCronWaitTime(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch);

    public readonly bool IsFirst => (this.Last == DateTimeOffset.UnixEpoch);

    public readonly AKBCronWaitTime Next(DateTimeOffset now) {
        if (this.Last == DateTimeOffset.UnixEpoch) {
            return new AKBCronWaitTime(Current: now, Last: now);
        } else {
            return new AKBCronWaitTime(Current: now, Last: this.Current);
        }
    }
}

public sealed class AKBCronItem<TItem> {
    public static AKBCronItem<TItem> EnableItem(TItem item) => new AKBCronItem<TItem>(true, item);
    public static AKBCronItem<TItem> DisableItem() => new AKBCronItem<TItem>(false, default!);
    private readonly bool _Enable;
    private readonly TItem _Item;

    private AKBCronItem(bool enable, TItem item) {
        this._Enable = enable;
        this._Item = item;
    }
    public bool TryGet([MaybeNullWhen(false)] out TItem item) {
        if (this._Enable) {
            item = this._Item;
            return true;
        } else {
            item = default!;
            return false;
        }
    }

}

public sealed partial class AKBCron<TItem>
    : AKBBaseParameterSource<AKBCronItem<TItem>>
    , IDisposable {
    private readonly TimeProvider _TimeProvider;
    private readonly AKBCronOptions _Options;

    public Func<AKBCronWaitTime, TimeSpan> GetWaitTime { get; set; }

    public readonly AKBResultSink<TItem> NextCron;

    public AKBCron(
        Func<AKBCronWaitTime, TimeSpan> getWaitTime,
        string name,
        System.TimeProvider? timeProvider,
        AKBCronOptions? options
        ) : base(name, new AKBBaseOptions(options) { MaxDegreeOfParallelism = 1 }) {
        this.GetWaitTime = getWaitTime;
        this._TimeProvider = timeProvider ?? System.TimeProvider.System;
        this._Options = (options ?? new());

        this.NextCron = new AKBResultSink<TItem>($"{name}.{nameof(NextCron)}");
    }

    private void Dispose(bool disposing) {
        if (this.IsDone) { return; }
        this.ProcessDone(disposing, new AKBExecutionContext(), CancellationToken.None).Wait();
    }

    ~AKBCron() {
        this.Dispose(disposing: false);
    }

    public void Dispose() {
        this.Dispose(disposing: true);
        System.GC.SuppressFinalize(this);
    }
    public bool IsRunning => (this._LoopCts is { }) && (this._LoopTask.IsCompleted);
    private Task _LoopTask = Task.CompletedTask;
    private CancellationTokenSource? _LoopCts;
    private CancellationTokenSource? _ExecuteCts;
    protected override async Task ProcessValueInner(AKBCronItem<TItem> value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (value.TryGet(out var itemValue)) {
            // enable
            if (this.IsRunning) {
                // already running
                return;
            } else {
                var loopCts = this._LoopCts = new CancellationTokenSource();
                var executeCts = this._ExecuteCts = new CancellationTokenSource();
                this._LoopTask = this.ExecuteLoop(itemValue, executionContext, loopCts.Token, executeCts.Token);
                return;
            }
        } else {
            // disable
            if (this.IsRunning) {
                if (this._LoopCts is { } loopCts) {
                    this._LoopCts = null;
                    await loopCts.CancelAsync().ConfigureAwait(false);
                }
                var loopTask = this._LoopTask;
                this._LoopTask = Task.CompletedTask;
                await loopTask.ConfigureAwait(false);
                return;
            } else {
                // already disabled
                return;
            }
        }
    }

    private async Task ExecuteLoop(
        TItem itemValue,
        AKBExecutionContext executionContext,
        CancellationToken cancellationLoop,
        CancellationToken cancellationExecute) {
        try {
            AKBCronWaitTime cronWaitTime = AKBCronWaitTime.Create();
            DateTimeOffset lastRun = DateTimeOffset.UnixEpoch;
            while (!cancellationExecute.IsCancellationRequested
                && !cancellationLoop.IsCancellationRequested
                && this.NextCron.GetResultSinkIsConnected()) {

                var now = this._TimeProvider.GetLocalNow();
                cronWaitTime = cronWaitTime.Next(now);
                var tsWait = this._Options.GetWaitTime(cronWaitTime, this.GetWaitTime);

                try {
                    await Task.Delay(tsWait, cancellationExecute).ConfigureAwait(false);
                } catch {
                    return;
                }

                try {
                    await this.NextCron.NextValue(itemValue, executionContext, cancellationExecute).ConfigureAwait(false);
                } catch (System.Exception error) {
                    await this.ProcessError(error, executionContext, cancellationExecute).ConfigureAwait(false);
                    if (this.NextCron.GetResultSinkIsConnected()) {
                        continue;
                    } else {
                        break;
                    }
                }

            }
        } finally {
            this._LoopTask = Task.CompletedTask;
            this._LoopCts = default;
            this._ExecuteCts = default;
        }
    }

    protected override Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextCron.NextError(error, executionContext, cancellation);

    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        try {
            if (this._LoopCts is { } loopCts) {
                this._LoopCts = default;
                loopCts.Cancel();
            }
        } catch {
        }

        try {
            if (this._ExecuteCts is { } executeCts) {
                this._ExecuteCts = default;
                if (force) {
                    executeCts.Cancel();
                } else {
                    await this._LoopTask.ConfigureAwait(false);
                }
            }
        } catch {
        }
    }
}
