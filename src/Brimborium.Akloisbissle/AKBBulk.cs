namespace Brimborium.Akloisbissle;

public sealed class AKBBulkOptions {
    public bool IsEnabled { get; set; } = true;
    public int ChannelSize { get; set; } = -1;
    public int MaxBufferSize { get; set; } = -1;
    public int CancelDelayMS { get; set; } = 100;
}

public sealed class AKBBulk<T>
    : AKBBaseResultSink<List<T>>
    , IAKBParameterSource<T>
    , IAKBResultSink<List<T>>
    , IDisposable {
    private readonly CancellationTokenSource _CancellationTokenSource = new();
    private readonly Channel<AKBBulkItem<T>> _Channel;
    private readonly int _MaxBufferSize;
    private readonly int _CancelDelayMS;
    private readonly ChannelWriter<AKBBulkItem<T>> _ChannelWriter;

    public readonly AKBResultSinkLast<bool> IsEnabled;
    public AKBBulk(
        string name
        ) : this(default, default, name) {
    }

    public AKBBulk(
        Channel<AKBBulkItem<T>>? channel,
        AKBBulkOptions? options,
        string name) : base(name) {
        options ??= new();
        this._Channel = channel ?? CreateChannel(options.ChannelSize);
        this._MaxBufferSize = options.MaxBufferSize;
        this._CancelDelayMS = options.CancelDelayMS;
        this._ChannelWriter = this._Channel.Writer;
        this.IsEnabled = new AKBResultSinkLast<bool>($"{name}.IsEnabled");
    }

    private static Channel<AKBBulkItem<T>> CreateChannel(int channelSize) {
        if (channelSize < 0) {
            return Channel.CreateUnbounded<AKBBulkItem<T>>();
        } else {
            return Channel.CreateBounded<AKBBulkItem<T>>(channelSize);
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
    public IDisposable ConnectTo(IAKBParameterSource<List<T>> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<List<T>>(this, nextParameterSource));

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public async Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._ChannelWriter.WriteAsync(new AKBBulkItem<T>(value, executionContext, cancellation), cancellation).ConfigureAwait(false);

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
    public Task ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public async Task ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // already done
        } else {
            this._ChannelWriter.Complete();
            if (force && this._IsExecuteLoopRunning) {
                this._CancellationTokenSource.CancelAfter(this._CancelDelayMS);
            }

            await this.IsEnabled.ProcessDone(force, executionContext, cancellation).ConfigureAwait(false);

            await this._TaskExecuteLoop.ConfigureAwait(false);

            await this.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }


    private readonly System.Threading.Lock _Lock = new();
    private bool _IsExecuteLoopRunning;
    private Task _TaskExecuteLoop = Task.CompletedTask;
    private async Task ExecuteLoopAsync(CancellationToken cancellation) {
        try {
            List<AKBBulkItem<T>> list = new();
            var channelReader = this._Channel.Reader;
            while (false == cancellation.IsCancellationRequested) {
                // read from channel
                {
                    if (channelReader.TryRead(out var item)) {
                        list.Add(item);
                        if (this._MaxBufferSize < 0) {
                            continue;
                        } else if (list.Count < this._MaxBufferSize) {
                            continue;
                        }
                    }
                }

                // process list, if not empty
                {
                    if (0 < list.Count) {
                        List<T> listItems = new(list.Count);
                        foreach (var item in list) {
                            listItems.Add(item.Value);
                        }
                        var listExecutionContext = list[0].ExecutionContext;
                        var listCancellation = list[0].Cancellation;
                        list.Clear();

                        try {
                            await this.WriteValue(listItems, listExecutionContext, listCancellation).ConfigureAwait(false);
                        } catch (System.Exception error) {
                            await this.WriteError(error, listExecutionContext, listCancellation).ConfigureAwait(false);
                        }
                        continue;
                    }
                }

                // wait for channel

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

public sealed record AKBBulkItem<T>(T Value, IAKBExecutionContext ExecutionContext, CancellationToken Cancellation);

