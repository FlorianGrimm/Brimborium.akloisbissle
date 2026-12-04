namespace Brimborium.Akloisbissle.Blocks;

public interface IAKBResultSinkNext<T> : IAKBConnectionPoint {

    /// <summary>
    /// Process the value (by sending to the next parameter source).
    /// </summary>
    /// <param name="value">The value to process</param>
    /// <param name="executionContext"></param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffered.</returns>
    Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// An error occurred - propagate.
    /// </summary>
    /// <param name="error">The error that occurred</param>
    /// <param name="executionContext">The execution context is same for one request.</param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffered.</returns>
    Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// No more <see cref="NextValue(T, AKBExecutionContext, CancellationToken)"/> - not more input.
    /// </summary>
    /// <param name="force">true - terminate immediately; false - run to the end normally.</param>
    /// <param name="executionContext">The execution context is same for one request.</param>
    /// <param name="cancellation">stop or throw an exception</param>
    /// <returns>Task finished when is handled or buffer are empty.</returns>
    Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);
}

public interface IAKBResultSink<T> : IAKBConnectionPoint {
    /// <summary>
    /// Information if is connected.
    /// </summary>
    /// <returns>true if is connected.</returns>
    bool GetResultSinkIsConnected();

    /// <summary>
    /// Connect this result sink to the next parameter source. The connection is established and the next parameter source is informed about the connection.
    /// </summary>
    /// <param name="nextParameterSource">the next parameter source to connect to.</param>
    /// <returns>A disposable that can be used to disconnect the connection.</returns>
    IDisposable ConnectTo(IAKBParameterSource<T> nextParameterSource);
}

public interface IAKBResultSinkFull<T> 
    : IAKBConnectionPoint
    , IAKBResultSinkNext<T> 
    , IAKBResultSink<T> {
}