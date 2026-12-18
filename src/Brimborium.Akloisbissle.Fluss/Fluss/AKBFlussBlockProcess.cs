namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussBlockProcess<TIn>
    : IAKBFlussBlockProcess<TIn>
    , IAKBFlussBlockProcessConnectSink<TIn> {
    protected readonly string Name;
    protected readonly IAKBLogger? Logger;

    protected readonly bool OnErrorSetDone;
    protected readonly AKBMaxDegreeOfParallelism MaxDegreeOfParallelism;

    protected bool IsDone;

    public AKBFlussBlockProcess(
            string name,
            IAKBLogger? logger,
            AKBBlockOptions? blockOptions
        ) {
        this.Name = name;
        this.Logger = logger;
        if (blockOptions is { }) {
            this.OnErrorSetDone = blockOptions.OnErrorSetDone;
            this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(blockOptions.MaxDegreeOfParallelism);
        } else {
            this.OnErrorSetDone = false;
            this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(0);
        }
    }

    public bool GetIsDone() => this.IsDone;

    public virtual async Task NextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            throw new AKBAlreadyDoneException("Already done");
        }
        await this.MaxDegreeOfParallelism.WaitValueAsync(cancellation).ConfigureAwait(false);
        try {
            try {
                await this.HandleNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
            } catch (System.Exception error) {
                await this.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
            }
        } finally {
            this.MaxDegreeOfParallelism.ReleaseValue();
        }
    }

    public virtual async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (false == this.IsDone && true == this.OnErrorSetDone) {
            if (error is AKBAlreadyDoneException) {
                try {
                    await this.NextDoneAsync(false, executionContext, cancellation).ConfigureAwait(false);
                    return;
                } catch {
                    // TODO: Handle
                }
            }
        }
        try {
            await this.HandleNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        } catch {
            // TODO: Handle
        }
    }

    public virtual async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            return;
        } else {
            this.IsDone = true;
            await this.MaxDegreeOfParallelism.WaitDoneAsync(cancellation).ConfigureAwait(false);
            try {
                await this.HandleNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
            } finally {
                this.MaxDegreeOfParallelism.ReleaseDone();
            }
        }
    }

    public virtual Task HandleNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public virtual Task HandleNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public virtual Task HandleNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }


    public virtual Task WriteValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public virtual Task WriteErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public virtual Task WriteDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    private IAKBConnection<TIn>? _IncomingConnection;
    public bool GetIsConnectedFrom() => HandleAKBFlussBlockProcessConnectSink<TIn>.IsConnectedFrom(ref this._IncomingConnection);

    void IAKBFlussBlockProcessConnectSink<TIn>.OnConnectedFrom(IAKBConnection<TIn> connection) => HandleAKBFlussBlockProcessConnectSink<TIn>.OnConnectedFrom(connection, ref this._IncomingConnection);

    void IAKBFlussBlockProcessConnectSink<TIn>.OnDisconnectedFrom(IAKBConnection<TIn> connection) => HandleAKBFlussBlockProcessConnectSink<TIn>.OnDisconnectedFrom(connection, ref this._IncomingConnection);
}

public static class HandleAKBFlussBlockProcessConnectSink<TIn> {
    public static bool IsConnectedFrom(ref IAKBConnection<TIn>? incomingConnection) {
        while (true) {
            var currentIncomingConnection = incomingConnection;
            if (currentIncomingConnection is null) {
                return true;
            } else if (currentIncomingConnection.GetIsDisconnected()) {
                var nextConnection = currentIncomingConnection.GetNext();
                var oldConnection = System.Threading.Interlocked.CompareExchange(
                    ref incomingConnection,
                    nextConnection,
                    currentIncomingConnection);
                continue;
            } else {
                return true;
            }
        }
    }

    public static void OnConnectedFrom(IAKBConnection<TIn> connection, ref IAKBConnection<TIn>? incomingConnection) {
        while (true) {
            var currentIncomingConnection = incomingConnection;
            if (currentIncomingConnection is null) {
                return;
            } else {
                connection.SetNext(currentIncomingConnection);
            }
            var oldConnection = System.Threading.Interlocked.CompareExchange(
                ref incomingConnection,
                connection,
                currentIncomingConnection);
            if (ReferenceEquals(oldConnection, currentIncomingConnection)) {
                return;
            } else {
                continue;
            }
        }
    }

    public static void OnDisconnectedFrom(IAKBConnection<TIn> connection, ref IAKBConnection<TIn>? incomingConnection) {
        connection.SetIsDisconnected();
        while (true) {
            var currentIncomingConnection = incomingConnection;
            if (currentIncomingConnection is null) {
                return;
            }
            if (currentIncomingConnection.GetIsDisconnected()) {
                var nextConnection = currentIncomingConnection.GetNext();
                var oldConnection = System.Threading.Interlocked.CompareExchange(
                    ref incomingConnection,
                    nextConnection,
                    currentIncomingConnection);
                if (ReferenceEquals(oldConnection, currentIncomingConnection)) {
                    break;
                } else {
                    continue;
                }
            } else {
                return;
            }
        }
    }
}
