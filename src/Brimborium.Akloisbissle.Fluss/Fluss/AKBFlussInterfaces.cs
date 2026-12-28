namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Defines an AKB flow process.
/// </summary>
public interface IAKBFlussProcess {
    /// <summary>
    /// Get the Name
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Get IsDone.
    /// </summary>
    /// <returns>true - this is done</returns>
    bool GetIsDone();

    /// <summary>
    /// Get the mode.
    /// </summary>
    AKBFlussProcessMode ProcessMode { get; }
}

/// <summary>
/// Process
/// </summary>
/// <typeparam name="TValue">Value</typeparam>
public interface IAKBFlussProcess<TValue> : IAKBFlussProcess {
    /// <summary>
    /// Processes the next value.
    /// </summary>
    /// <param name="value">The value to process.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous processing operation.</returns>
    Task ProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Processes an error emitted by an upstream block.
    /// </summary>
    /// <param name="error">The exception describing the upstream error.</param>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous error-processing operation.</returns>
    Task ProcessErrorAsync(System.Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Signals that upstream processing is complete.
    /// if this has more than 1 active/running incoming connection the connection IsCompleted and the call returns.
    /// this <see cref="IAKBFlussProcess.ProcessMode"/> returns <see cref="AKBFlussProcessMode.Completing"/>
    /// if this has a ongoing call to <see cref="ProcessValueAsync(TValue, AKBExecutionContext, CancellationToken)"/> this is awaited.
    /// if this buffers values, the call awaits until the buffer is empty 
    /// if this has 1 active/runnning incoming connection the call waits.
    /// if this has no active/running incoming connection the call returns.
    /// after the ProcessValueAsynd and the downstream IsCompleted this <see cref="IAKBFlussProcess.ProcessMode"/> returns <see cref="AKBFlussProcessMode.Completed"/>.
    /// </summary>
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous completion operation.</returns>
    Task ProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Advances the asynchronous operation to the next finish step.
    /// </summary>
    /// <param name="cancellation">Propagates notification that the operation should be canceled.</param>
    /// <returns>A task that represents the asynchronous finish operation.</returns>
    Task ProcessFinishAsync(CancellationToken cancellation);
}

/// <summary>
/// Defines a source that connects to a process in a flow.
/// </summary>
/// <typeparam name="TValue">The type of value exchanged by the source and connected process.</typeparam>
public interface IAKBFlussProcessSource<TValue> {
    /// <summary>
    /// Connect two <see cref="IAKBFlussProcess"/>
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    IAKBFlussConnection<TValue> Connect(IAKBFlussProcess<TValue> target);

    /// <summary>
    /// Determines if there is a outgoing connection.
    /// </summary>
    /// <returns>true one or more connection (that is GetIsDone()==false) exists.</returns>
    bool HasOutgoingConnection();
}

/// <summary>
/// /
/// </summary>
public interface IAKBFlussProcessTarget {
    /// <summary>
    /// Determines if there is a incoming connection.
    /// </summary>
    /// <returns>true one or more connection (that is GetIsDone()==false) exists.</returns>
    bool HasIncomingConnection();

    /// <summary>
    /// Internal use - Add a connection
    /// </summary>
    /// <param name="incomingConnection">a new incoming connection</param>
    void AddIncomingConnection(IAKBConnection incomingConnection);

    /// <summary>
    /// Internal use - remove a connection
    /// </summary>
    /// <param name="incomingConnection">a (old) incoming connection</param>
    void RemoveIncomingConnection(IAKBConnection incomingConnection);
}

/// <summary>
/// /
/// </summary>
public interface IAKBConnection : IAKBFlussProcess {
    /// <summary>
    /// /
    /// </summary>
    /// <returns></returns>
    IAKBFlussProcess GetSource();

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IAKBFlussProcess GetTarget();
}

/// <summary>
/// /
/// </summary>
/// <typeparam name="TTarget"></typeparam>
public interface IAKBFlussConnection<TTarget> : IAKBFlussProcess<TTarget>, IAKBConnection {
}


/// <summary>
/// ?? rethink ??
/// </summary>
/// <typeparam name="TSource">??</typeparam>
/// <typeparam name="TTarget">??</typeparam>
public interface IAKBConnection<TSource, TTarget> {
    IAKBFlussProcess<TSource> GetSource();
    IAKBFlussProcess<TTarget> GetTarget();
}
