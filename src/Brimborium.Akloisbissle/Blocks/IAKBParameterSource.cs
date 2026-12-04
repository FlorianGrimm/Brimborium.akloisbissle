namespace Brimborium.Akloisbissle.Blocks;

public interface IAKBParameterSourceProcess<T> : IAKBConnectionPoint {
    /// <summary>
    /// Process the value.
    /// </summary>
    /// <param name="value">The value to process</param>
    /// <param name="executionContext"></param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffered.</returns>
    Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// An error occurred - propagate.
    /// </summary>
    /// <param name="error">The error that occurred</param>
    /// <param name="executionContext">The execution context is same for one request.</param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffered.</returns>
    Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Signals no more <see cref="ProcessValue(T, AKBExecutionContext, CancellationToken)"/> - not more input.
    /// </summary>
    /// <param name="force">true - terminate immediately; false - run to the end normally.</param>
    /// <param name="executionContext">The execution context is same for one request.</param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffer are empty.</returns>
    Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);
}

public interface IAKBParameterSource<T> : IAKBConnectionPoint, IAKBParameterSourceProcess<T> {
    /// <summary>
    /// Information if is done.
    /// </summary>
    /// <returns>true if done.</returns>
    bool GetIsDone();

    /// <summary>
    /// Called within <see cref="IAKBResultSink{T}.ConnectTo(IAKBParameterSource{T})">
    /// </summary>
    /// <param name="previousSink"></param>
    void OnConnected(AKBConnection<T> connection);

    /// <summary>
    /// Handles a connection that has disconnected.
    /// </summary>
    /// <param name="connection">The connection that disconnected.</param>
    void OnDisconnected(AKBConnection<T> connection);

    /// <summary>
    /// Information if is connected.
    /// </summary>
    /// <returns>true if is connected.</returns>
    bool GetParameterSourceIsConnected();
}

