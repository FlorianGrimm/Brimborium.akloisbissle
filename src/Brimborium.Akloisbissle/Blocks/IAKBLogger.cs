namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides asynchronous logging for process values, errors, completion, and newly created connection points.
/// </summary>
public interface IAKBLogger {
    /// <summary>
    /// Logs a process value through the specified connection point.
    /// </summary>
    /// <typeparam name="T">The type of the process value.</typeparam>
    /// <param name="at">The timestamp of the logging event.</param>
    /// <param name="value">The process value to log.</param>
    /// <param name="block">The connection point through which the value is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessValue<T>(DateTimeOffset at, T value, IAKBConnectionPoint block, string executionContextId);

    /// <summary>
    /// Logs a process error through the specified connection point.
    /// </summary>
    /// <param name="at">The timestamp of the logging event.</param>
    /// <param name="error">The exception representing the process error.</param>
    /// <param name="block">The connection point through which the error is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation. </returns>
    Task LogProcessError(DateTimeOffset at, Exception error, IAKBConnectionPoint block, string executionContextId);

    /// <summary>
    /// Logs the completion of a process through the specified connection point.
    /// </summary>
    /// <param name="at">The timestamp of the logging event.</param>
    /// <param name="force">Indicates whether the completion should be forced.</param>
    /// <param name="block">The connection point through which the completion is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessDone(DateTimeOffset at, bool force, IAKBConnectionPoint block, string executionContextId);
    
}
