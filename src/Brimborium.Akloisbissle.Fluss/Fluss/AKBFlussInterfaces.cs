namespace Brimborium.Akloisbissle.Fluss;

public interface IAKBFlussProcess {
    string Name { get; }
    bool GetIsDone();
}

/// <summary>
/// Process
/// </summary>
/// <typeparam name="TValue">Value</typeparam>
public interface IAKBFlussProcess<TValue> {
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
    /// <param name="executionContext">The context associated with the flow execution.</param>
    /// <param name="cancellation">A token used to cancel processing.</param>
    /// <returns>A task that represents the asynchronous completion operation.</returns>
    Task NextDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation);

    /// <summary>
    /// Advances the asynchronous operation to the next finish step.
    /// </summary>
    /// <param name="cancellation">Propagates notification that the operation should be canceled.</param>
    /// <returns>A task that represents the asynchronous finish operation.</returns>
    Task NextFinishAsync(CancellationToken cancellation);
}

public interface IAKBFlussProcessSource<TValue> {
    IAKBFlussConnection<TValue> Connect(IAKBFlussProcess<TValue> next);
}

public interface IAKBFlussConnection<TTarget>: IAKBFlussProcess<TTarget> {
    IAKBFlussProcess<TTarget> GetTarget();
}


public interface IAKBConnection<TSource, TTarget> {
    IAKBFlussProcess<TSource> GetSource();
    IAKBFlussProcess<TTarget> GetTarget();
}
