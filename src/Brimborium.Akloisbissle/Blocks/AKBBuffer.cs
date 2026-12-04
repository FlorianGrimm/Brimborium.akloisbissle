namespace Brimborium.Akloisbissle.Blocks;

public sealed class AKBBufferOptions {
    public int ChannelSize { get; set; } = -1;
    public int CancelDelayMS { get; set; } = 100;
}


public sealed class AKBBuffer<T>
    : AKBBaseResultSink<T>
    , IAKBParameterSource<T>
    , IAKBResultSink<T>
    , IDisposable {
    private readonly CancellationTokenSource _CancellationTokenSource = new();
    private readonly Channel<AKBBufferItem<T>> _Channel;
    private readonly int _CancelDelayMS;
    private readonly ChannelWriter<AKBBufferItem<T>> _ChannelWriter;

    public AKBBuffer(
        string name
        ) : this(default, default, name) {
    }

    public AKBBuffer(
        Channel<AKBBufferItem<T>>? channel,
        AKBBufferOptions? options,
        string name) : base(name) {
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

    private AKBConnection<T>? _Connection;

    /// <inheritdoc />
    public void OnConnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);
    }

    /// <inheritdoc />
    public void OnDisconnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);
    }

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    /// <inheritdoc />
    public async Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._ChannelWriter.WriteAsync(new AKBBufferItem<T>(value, executionContext, cancellation), cancellation).ConfigureAwait(false);

        if (!this._IsExecuteLoopRunning) {
            using (this._Lock.EnterScope()) {
                if (!this._IsExecuteLoopRunning) {
                    this._IsExecuteLoopRunning = true;
                    this._TaskExecuteLoop = this.ExecuteLoopAsync(this._CancellationTokenSource.Token);
                }
            }
        }
    }

    /// <inheritdoc />
    public Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // already done
        } else {
            this._ChannelWriter.Complete();
            if (force && this._IsExecuteLoopRunning) {
                this._CancellationTokenSource.CancelAfter(this._CancelDelayMS);
            }
            await this._TaskExecuteLoop.ConfigureAwait(false);
            await this.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    private readonly System.Threading.Lock _Lock = new();
    private bool _IsExecuteLoopRunning;
    private Task _TaskExecuteLoop = Task.CompletedTask;
    private async Task ExecuteLoopAsync(CancellationToken cancellation) {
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
