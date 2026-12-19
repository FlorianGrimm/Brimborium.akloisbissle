namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Defines a processing block that receives values, errors, and completion notifications
/// in a flow.
/// </summary>
/// <typeparam name="TIn">The type of value processed by the block.</typeparam>
public interface IAKBFlussBlockProcess<TIn> {
    /// <summary>
    /// Gets whether the processing block has completed.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when processing is complete; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    bool GetIsDone();

    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task NextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);
    
    /// <summary>
    /// Processes an error emitted by an upstream block.
    /// </summary>
    /// <param name="error">The exception describing the upstream error.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous error-processing operation.</returns>
    Task NextErrorAsync(System.Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);
    
    /// <summary>
    /// Signals that upstream processing is complete.
    /// </summary>
    /// <param name="force">
    /// <see langword="true"/> to force completion; otherwise, <see langword="false"/>
    /// to complete normally.
    /// </param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous completion operation.</returns>
    Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);
}

/// <summary>
/// Defines a source block that can connect to downstream processing blocks.
/// </summary>
/// <typeparam name="TOut">The type of value emitted by the source.</typeparam>
public interface IAKBFlussBlockConnectSource<TOut> {
    /// <summary>
    /// Gets whether the source is currently connected to a downstream block.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when at least one downstream block is connected;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    bool GetIsConnected();

    /// <summary>
    /// Connects this source to a downstream processing block.
    /// </summary>
    /// <param name="nextBlock">The processing block to connect.</param>
    /// <returns>The connection established between this source and <paramref name="nextBlock"/>.</returns>
    IAKBConnection<TOut> Connect(IAKBFlussBlockProcess<TOut> nextBlock);

    /// <summary>
    /// Disconnects this source from a downstream processing block.
    /// </summary>
    /// <param name="connectionToDisconnect">The connection to the processing block to disconnect.</param>
    ValueTask DisconnectAsync(IAKBConnection<TOut> connectionToDisconnect);
}

/// <summary>
/// Combines processing and source capabilities for a flow block.
/// </summary>
/// <typeparam name="T">The type of value processed and emitted by the block.</typeparam>
public interface IAKBFlussBlockProcessConnectSource<T> : IAKBFlussBlockProcess<T>, IAKBFlussBlockConnectSource<T> {
}

/// <summary>
/// Defines a sink block that tracks connections from upstream source blocks.
/// </summary>
/// <typeparam name="T">The type of value received from upstream connections.</typeparam>
public interface IAKBFlussBlockProcessConnectSink<T> {
    /// <summary>
    /// Gets whether the block is connected to an upstream source.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when at least one upstream connection exists;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    bool GetIsConnectedFrom();

    /// <summary>
    /// Handles the creation of an upstream connection.
    /// </summary>
    /// <param name="connection">The connection established from an upstream source.</param>
    void OnConnectedFrom(IAKBConnection<T> connection);

    /// <summary>
    /// Handles the removal of an upstream connection.
    /// </summary>
    /// <param name="connectionToDisconnect">The connection removed from the upstream source.</param>
    ValueTask OnDisconnectedFromAsync(IAKBConnection<T> connectionToDisconnect);
}


public interface IAKBConnection<TOut>
    : IAKBFlussBlockProcess<TOut>
    , IAsyncDisposable {
    IAKBFlussBlockProcess<TOut> NextBlock { get; }

    void SetNext(IAKBConnection<TOut> connection);
    IAKBConnection<TOut>? GetNext();
    void SetIsDisconnected();
    bool GetIsDisconnected();
}