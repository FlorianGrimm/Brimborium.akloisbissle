namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Provides the base implementation for a process block that receives values and manages lifecycle, errors, and
/// completion.
/// </summary>
/// <typeparam name="TIn">The type of value received by the process.</typeparam>
public abstract class AKBFlussBlockProcess<TIn>
    : IAKBFlussBlockProcess<TIn>
    , IAKBFlussBlockProcessConnectSink<TIn> {
    /// <summary>
    /// Gets the name used to identify this process block in logs.
    /// </summary>
    protected readonly string Name;

    /// <summary>
    /// Gets the concurrency limiter used while processing values.
    /// </summary>
    protected readonly AKBMaxDegreeOfParallelism MaxDegreeOfParallelism;

    /// <summary>
    /// Gets or sets whether this process block has completed.
    /// </summary>
    protected bool IsDone;

    protected readonly AKBBlockLogger? BlockLogger;

    protected readonly bool OnErrorSetDone;

    /// <summary>
    /// Initializes a process block with its name, optional logger, and options.
    /// </summary>
    /// <param name="name">The name used to identify the process block.</param>
    /// <param name="blockLogger">The logger to use, or <see langword="null"/> to disable logging.</param>
    /// <param name="blockOptions">Options for the block, or <see langword="null"/> for default behavior.</param>
    public AKBFlussBlockProcess(
        string name,
        AKBBlockLogger? blockLogger,
        AKBBlockOptions? blockOptions
    ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
        if (blockOptions is { }) {
            this.OnErrorSetDone = blockOptions.OnErrorSetDone;
            this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(blockOptions.MaxDegreeOfParallelism);
        } else {
            this.OnErrorSetDone = false;
            this.MaxDegreeOfParallelism = new AKBMaxDegreeOfParallelism(0);
        }
    }

    /// <summary>
    /// Gets whether this process block has completed.
    /// </summary>
    /// <returns><see langword="true"/> if the block has completed; otherwise, <see langword="false"/>.</returns>
    public bool GetIsDone() => this.IsDone;

    /// <summary>
    /// Processes an incoming value, subject to the configured concurrency limit.
    /// Errors from the value handler are passed to <see cref="NextErrorAsync"/>.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing.</returns>
    /// <exception cref="AKBAlreadyDoneException">The process block has already completed.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    public virtual async Task NextValueAsync(
        TIn value,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    ) {
        if (this.IsDone) {
            throw new AKBAlreadyDoneException("Already done");
        }
        this.BlockLogger?.LogValue(value, this.Name, executionContext.ContextId);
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

    /// <summary>
    /// Logs and forwards an error to the error handler. Depending on the block options,
    /// an already-done error may also trigger completion.
    /// </summary>
    /// <param name="error">The error to handle.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel error handling.</param>
    /// <returns>A task that represents the asynchronous error handling.</returns>
    public virtual async Task NextErrorAsync(
        Exception error,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    ) {
        this.BlockLogger?.LogError(error, this.Name, executionContext.ContextId);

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

    /// <summary>
    /// Marks the process block as complete, waits for in-flight value processing to finish,
    /// and invokes the completion handler.
    /// </summary>
    /// <param name="force">Whether completion is forced; passed to the completion handler and logger.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel the wait or completion handler.</param>
    /// <returns>A task that represents the asynchronous completion.</returns>
    public virtual async Task NextDoneAsync(
        bool force,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    ) {
        if (this.IsDone) {
            return;
        } else {
            this.IsDone = true;

            this.BlockLogger?.LogDone(force, this.Name, executionContext.ContextId);

            await this.MaxDegreeOfParallelism.WaitDoneAsync(cancellation).ConfigureAwait(false);
            try {
                await this.HandleNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
            } finally {
                this.MaxDegreeOfParallelism.ReleaseDone();
            }
        }
    }

    /// <summary>
    /// Handles a value received by this process block.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous handling.</returns>
    public abstract Task HandleNextValueAsync(
        TIn value,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    );

    /// <summary>
    /// Handles an error received by this process block.
    /// </summary>
    /// <param name="error">The error to handle.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel error handling.</param>
    /// <returns>A task that represents the asynchronous handling.</returns>
    public abstract Task HandleNextErrorAsync(
        Exception error,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    );

    /// <summary>
    /// Handles completion of this process block.
    /// </summary>
    /// <param name="force">Whether completion is forced.</param>
    /// <param name="executionContext">The context associated with this execution.</param>
    /// <param name="cancellation">A token used to cancel completion handling.</param>
    /// <returns>A task that represents the asynchronous handling.</returns>
    public abstract Task HandleNextDoneAsync(
        bool force,
        AKBExecutionContext executionContext,
        CancellationToken cancellation
    );

    // IAKBFlussBlockProcessConnectSink<TIn>
    
    private IAKBConnection<TIn>? _IncomingConnection;

    /// <summary>
    /// Checks the state of the incoming connection.
    /// </summary>
    /// <returns>
    /// The result returned by the connection sink helper for the current incoming connection.
    /// </returns>
    public bool GetIsConnectedFrom() => HandleAKBFlussBlockProcessConnectSink<TIn>.IsConnectedFrom(ref this._IncomingConnection);

    void IAKBFlussBlockProcessConnectSink<TIn>.OnConnectedFrom(IAKBConnection<TIn> connection) => HandleAKBFlussBlockProcessConnectSink<TIn>.OnConnectedFrom(connection, ref this._IncomingConnection);

    ValueTask IAKBFlussBlockProcessConnectSink<TIn>.OnDisconnectedFromAsync(IAKBConnection<TIn> connection) {
        HandleAKBFlussBlockProcessConnectSink<TIn>.OnDisconnectedFrom(connection, ref this._IncomingConnection);
#warning here
        return ValueTask.CompletedTask;
    }
}

/// <summary>
/// Maintains the incoming-connection chain for an
/// <see cref="IAKBFlussBlockProcessConnectSink{TIn}"/>.
/// </summary>
public static class HandleAKBFlussBlockProcessConnectSink<TIn> {
    /// <summary>
    /// Checks the incoming connection state and removes disconnected connections
    /// from the head of the chain.
    /// </summary>
    /// <param name="incomingConnection">The head of the incoming-connection chain.</param>
    /// <returns>The connection-state result.</returns>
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

    /// <summary>
    /// Adds a connection to the incoming-connection chain.
    /// </summary>
    /// <param name="connection">The connection to add.</param>
    /// <param name="incomingConnection">The head of the incoming-connection chain.</param>
    public static void OnConnectedFrom(
        IAKBConnection<TIn> connection,
        ref IAKBConnection<TIn>? incomingConnection
    ) {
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

    /// <summary>
    /// Marks a connection as disconnected and removes disconnected connections
    /// from the head of the incoming-connection chain.
    /// </summary>
    /// <param name="connection">The connection to disconnect.</param>
    /// <param name="incomingConnection">The head of the incoming-connection chain.</param>
    public static void OnDisconnectedFrom(
        IAKBConnection<TIn> connection,
        ref IAKBConnection<TIn>? incomingConnection
    ) {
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

