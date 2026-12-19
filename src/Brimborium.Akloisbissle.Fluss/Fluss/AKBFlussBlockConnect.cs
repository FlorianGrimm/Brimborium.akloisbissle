namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Represents a connection point for a downstream process block, managing connections and forwarding values, errors, and completion signals.
/// </summary>
/// <typeparam name="TOut">The type of values forwarded to the downstream connection.</typeparam>
public partial class AKBFlussBlockConnect<TOut>
    : IAKBFlussBlockProcessConnectSource<TOut> {
    protected readonly string Name;
    protected readonly AKBBlockLogger? BlockLogger;

    protected bool IsConnected;
    protected bool IsDone;
    protected ImmutableList<IAKBConnection<TOut>> ListNextBlock = ImmutableList<IAKBConnection<TOut>>.Empty;

    public AKBFlussBlockConnect(
        string name,
        AKBBlockLogger? blockLogger
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
    }

    public bool GetIsConnected() => this.IsConnected;

    public IAKBConnection<TOut> Connect(IAKBFlussBlockProcess<TOut> nextBlock) {
        AKBConnection<TOut> result;
        lock (this) {
            bool wasEmpty = 0 == this.ListNextBlock.Count;
            result = new AKBConnection<TOut>(this, nextBlock);
            this.ListNextBlock = this.ListNextBlock.Add(result);
            this.IsConnected = true;
            if (nextBlock is IAKBFlussBlockProcessConnectSink<TOut> sink) {
                sink.OnConnectedFrom(result);
            }
            this.InnerConnected(wasEmpty);
        }
        return result;
    }

    public async ValueTask DisconnectAsync(IAKBConnection<TOut> connectionToDisconnect) {
        IAKBConnection<TOut>? wasRemoved = default;
        bool isEmpty = false;
        lock (this) {
            foreach (var currentConnection in this.ListNextBlock) {
                if (currentConnection is { }
                    && ReferenceEquals(currentConnection, connectionToDisconnect)) {
                    this.ListNextBlock = this.ListNextBlock.Remove(currentConnection);
                    wasRemoved = currentConnection;
                    if (isEmpty = (this.ListNextBlock.Count == 0)) { 
                        this.IsConnected = false;
                    }
                    break;
                }
            }
        }
        if (wasRemoved is IAKBFlussBlockProcessConnectSink<TOut> sink) {
            await sink.OnDisconnectedFromAsync(wasRemoved);
        }

    }

    protected virtual void InnerConnected(bool isFirst) { }

    protected virtual void InnerDisconnected(bool isLast) { }

    public bool GetIsDone() => this.IsDone;

    public Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return this.ListNextBlock.NextValueAsync(value, executionContext, cancellation);
    }

    public Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return this.ListNextBlock.NextErrorAsync(error, executionContext, cancellation);
    }

    public Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        this.IsDone = true;
        return this.ListNextBlock.NextDoneAsync(force, executionContext, cancellation);
    }
}

public partial class AKBFlussBlockConnectAction<TOut>
    : AKBFlussBlockConnect<TOut> {
    public AKBFlussBlockConnectAction(
        string name,
        AKBBlockLogger? blockLogger
        ):base(name, blockLogger) {
    }

    protected override void InnerConnected(bool isFirst) {
        base.InnerConnected(isFirst);
    }

    protected override void InnerDisconnected(bool isLast) {
        base.InnerDisconnected(isLast);
    }
}

public static class AKBFlussBlockConnectingExtension {
    extension<TOut>(ImmutableList<IAKBConnection<TOut>> listNextBlock) {

        public async Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
            if (listNextBlock.Count == 0) {
                return;
            }
            if (listNextBlock.Count == 1) {
                await listNextBlock[0].NextBlock.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
                return;
            }
            {
                List<Exception>? listError = null;
                List<Task>? listTask = null;
                foreach (var connection in listNextBlock) {
                    Task task;
                    try {
                        task = connection.NextBlock.NextValueAsync(value, executionContext, cancellation);
                        if (task.IsCompletedSuccessfully) { continue; }
                        (listTask ??= new List<Task>()).Add(task);
                    } catch (System.Exception innerError) {
                        if (innerError is AKBAggregateException) {
                            // ignore
                        } else {
                            (listError ??= new()).Add(innerError);
                        }
                    }
                }
                if (listTask is { } tasks) {
                    foreach (var task in tasks) {
                        try {
                            await task.ConfigureAwait(false);
                        } catch (System.Exception innerError) {
                            if (innerError is AKBAggregateException) {
                                // ignore
                            } else {
                                (listError ??= new()).Add(innerError);
                            }
                        }
                    }
                }
                if (listError is { } errors) {
                    throw new AggregateException(errors);
                }
            }
        }

        public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
            if (listNextBlock.Count == 0) {
                return;
            }
            if (listNextBlock.Count == 1) {
                await listNextBlock[0].NextBlock.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
                return;
            }
            {
                List<Exception>? listError = null;
                List<Task>? listTask = null;
                foreach (var connection in listNextBlock) {
                    Task task;
                    try {
                        task = connection.NextBlock.NextErrorAsync(error, executionContext, cancellation);
                        if (task.IsCompletedSuccessfully) { continue; }
                        (listTask ??= new List<Task>()).Add(task);
                    } catch (System.Exception innerError) {
                        if (innerError is AKBAggregateException) {
                            // ignore
                        } else {
                            (listError ??= new()).Add(innerError);
                        }
                    }
                }
                if (listTask is { } tasks) {
                    foreach (var task in tasks) {
                        try {
                            await task.ConfigureAwait(false);
                        } catch (System.Exception innerError) {
                            if (innerError is AKBAggregateException) {
                                // ignore
                            } else {
                                (listError ??= new()).Add(innerError);
                            }
                        }
                    }
                }
                if (listError is { } errors) {
                    throw new AKBAggregateException(errors);
                }
            }
        }

        public async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
            if (listNextBlock.Count == 0) {
                return;
            }
            if (listNextBlock.Count == 1) {
                await listNextBlock[0].NextBlock.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
                return;
            }
            {
                List<Exception>? listError = null;
                List<Task>? listTask = null;
                foreach (var connection in listNextBlock) {
                    Task task;
                    try {
                        task = connection.NextBlock.NextDoneAsync(force, executionContext, cancellation);
                        if (task.IsCompletedSuccessfully) { continue; }
                        (listTask ??= new List<Task>()).Add(task);
                    } catch (System.Exception innerError) {
                        if (innerError is AKBAggregateException) {
                            // ignore
                        } else {
                            (listError ??= new()).Add(innerError);
                        }
                    }
                }
                if (listTask is { } tasks) {
                    foreach (var task in tasks) {
                        try {
                            await task.ConfigureAwait(false);
                        } catch (System.Exception innerError) {
                            if (innerError is AKBAggregateException) {
                                // ignore
                            } else {
                                (listError ??= new()).Add(innerError);
                            }

                        }
                    }
                }
                if (listError is { } errors) {
                    throw new AKBAggregateException(errors);
                }
            }
        }
    }
}

//