namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// /
/// </summary>
/// <typeparam name="TOut"></typeparam>
public interface IAKBProcess<TOut> {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation);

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


public interface IAKBProcessReceiver<TIn> {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task OnNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Processes an error emitted by an upstream block.
    /// </summary>
    /// <param name="error">The exception describing the upstream error.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous error-processing operation.</returns>
    Task OnNextErrorAsync(System.Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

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
    Task OnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);

}

#if false

/// <summary>
/// /
/// </summary>
/// <typeparam name="TValue"></typeparam>
public interface IAKBProcess<TValue> {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation);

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
/// Transformation sink
/// </summary>
/// <typeparam name="TOut"></typeparam>
public interface IAKBProcessTransform<TIn, TOut> {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task ProcessValueAsync(TIn value, IAKBProcess<TOut> sink, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Processes an error emitted by an upstream block.
    /// </summary>
    /// <param name="error">The exception describing the upstream error.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous error-processing operation.</returns>
    Task ProcessErrorAsync(System.Exception error, IAKBProcess<TOut> sink, AKBExecutionContext executionContext, CancellationToken cancellation);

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
    Task ProcessDoneAsync(bool force, IAKBProcess<TOut> sink, AKBExecutionContext executionContext, CancellationToken cancellation);

}

/// <summary>
/// /
/// </summary>
/// <typeparam name="TIn"></typeparam>
public interface IAKBProcessSource<TIn> {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task OnNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Processes an error emitted by an upstream block.
    /// </summary>
    /// <param name="error">The exception describing the upstream error.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous error-processing operation.</returns>
    Task OnNextErrorAsync(System.Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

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
    Task OnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);

}


/// <summary>
/// Defines a processing block that receives values, errors, and completion notifications
/// in a flow.
/// </summary>
/// <typeparam name="TValue">The type of value processed by the block.</typeparam>
public interface IAKBBlockParameter<TValue> : IAKBProcess<TValue> {
    /// <summary>
    /// Connects this source to a downstream processing block.
    /// </summary>
    /// <param name="source">The processing block to connect.</param>
    /// <returns>The connection established between <paramref name="source"/> and this sink.</returns>
    IAKBConnection<TValue> Connect(AKBBlockResult<TValue> source);

    /*
    /// <summary>
    /// Handles the creation of an upstream connection.
    /// </summary>
    /// <param name="connection">The connection established from an upstream source.</param>
    void OnConnectedFrom(IAKBConnectionSink<TValue> connection);

    /// <summary>
    /// Disconnects this source from a downstream processing block.
    /// </summary>
    /// <param name="connection">The connection to the processing block to disconnect.</param>
    ValueTask DisconnectAsync(IAKBConnectionSource<TValue> connection);

    /// <summary>
    /// Handles the removal of an upstream connection.
    /// </summary>
    /// <param name="connection">The connection removed from the upstream source.</param>
    ValueTask OnDisconnectedFromAsync(IAKBConnectionSink<TValue> connection);
    */
}

public interface IAKBConnection<TValue> {
    bool GetIsDone();
    //Task DisconnectAsync<TValue>(AKBConnectionPointBase<TValue> connectionPoint);
}
#endif