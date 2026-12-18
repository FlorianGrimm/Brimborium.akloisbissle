namespace Brimborium.Akloisbissle.Fluss;

public partial class AKBFlussBlockConnecting<TOut>
    : IAKBFlussBlockProcessConnectSource<TOut> {
    protected readonly string Name;
    protected readonly IAKBLogger? Logger;

    protected bool IsConnected;
    protected bool IsDone;
    protected ImmutableList<AKBConnection<TOut>> ListNextBlock = ImmutableList<AKBConnection<TOut>>.Empty;

    public AKBFlussBlockConnecting(
        string name,
        IAKBLogger? logger
        ) {
        this.Name = name;
        this.Logger = logger;
    }

    public bool GetIsConnected() => this.IsConnected;

    public AKBConnection<TOut> Connect(IAKBFlussBlockProcess<TOut> nextBlock) {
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

    public void Disconnect(IAKBFlussBlockProcess<TOut> nextBlock) {
        lock (this) {
            bool wasRemoved = false;
            foreach (var connection in this.ListNextBlock) {
                if (connection is { }
                    && ReferenceEquals(connection.NextBlock, nextBlock)) {
                    this.ListNextBlock = this.ListNextBlock.Remove(connection);
                    wasRemoved = true;
                    if (nextBlock is IAKBFlussBlockProcessConnectSink<TOut> sink) { 
                        sink.OnDisconnectedFrom(connection);
                    }
                    break;
                }
            }

            if (wasRemoved) {
                if (this.ListNextBlock.Count == 0) {
                    this.IsConnected = false;
                    this.InnerDisconnected(true);
                } else {
                    this.InnerDisconnected(false);
                }
            }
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

public static class AKBFlussBlockConnectingExtension {
    extension<TOut>(ImmutableList<AKBConnection<TOut>> listNextBlock) {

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
