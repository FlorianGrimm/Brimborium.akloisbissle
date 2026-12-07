namespace Brimborium.Akloisbissle.Blocks;

public sealed class AKBBufferOptions : AKBBaseOptions {
    public int ChannelSize { get; set; } = -1;
    public int CancelDelayMS { get; set; } = 100;
}

public sealed class AKBBuffer<T>
    : AKBBaseSourceSink<T, T>
    , IDisposable {
    private readonly CancellationTokenSource _CancellationTokenSource = new();
    private readonly Channel<AKBBufferItem<T>> _Channel;
    private readonly int _CancelDelayMS;
    private readonly ChannelWriter<AKBBufferItem<T>> _ChannelWriter;

    public AKBBuffer(
        string name,
        AKBBufferOptions? options = default,
        Channel<AKBBufferItem<T>>? channel = default
        ) : base(name, options) {
        options ??= new();
        this._Channel = channel ?? CreateChannel(options.ChannelSize);
        this._CancelDelayMS = options.CancelDelayMS;
        this._ChannelWriter = this._Channel.Writer;
    }

    private static Channel<AKBBufferItem<T>> CreateChannel(int channelSize) {
        if (channelSize < 0) {
            return Channel.CreateUnbounded<AKBBufferItem<T>>();
        } else {
            return Channel.CreateBounded<AKBBufferItem<T>>(channelSize);
        }
    }

    /// <inheritdoc />
    protected override async Task ProcessValueInner(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._ChannelWriter.WriteAsync(new AKBBufferItem<T>(value, executionContext, cancellation), cancellation).ConfigureAwait(false);

        if (!this._IsExecuteLoopRunning) {
            using (this._Lock.EnterScope()) {
                if (!this._IsExecuteLoopRunning) {
                    this._IsExecuteLoopRunning = true;
                    this._TaskExecuteValue = this.ExecuteValue(this._CancellationTokenSource.Token);
                }
            }
        }
    }

    /// <inheritdoc />
    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // already done
        } else {
            this._ChannelWriter.Complete();
            if (force && this._IsExecuteLoopRunning) {
                this._CancellationTokenSource.CancelAfter(this._CancelDelayMS);
            }
            await this._TaskExecuteValue.ConfigureAwait(false);
            await this.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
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
                            await this.WriteValue(item.Value, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                        } catch (System.Exception error) {
                            await this.WriteError(error, item.ExecutionContext, item.Cancellation).ConfigureAwait(false);
                        }
                        continue;
                    }
                }
                {
                    if (await channelReader.WaitToReadAsync(cancellation).ConfigureAwait(false)) {
                        continue;
                    } else {
                        break;
                    }
                }
            }
        } finally {
            this._IsExecuteLoopRunning = false;
        }
    }

    public void Dispose() {
        this._CancellationTokenSource.Dispose();
    }
}

public sealed record AKBBufferItem<T>(T Value, AKBExecutionContext ExecutionContext, CancellationToken Cancellation);
