namespace Brimborium.Akloisbissle.Blocks;

public interface IAKBLogger {
    /// <summary>
    /// Logs a process value through the specified connection point.
    /// </summary>
    /// <typeparam name="T">The type of the process value.</typeparam>
    /// <param name="value">The process value to log.</param>
    /// <param name="connectionPoint">The connection point through which the value is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint, string executionContextId);

    /// <summary>
    /// Logs a process error through the specified connection point.
    /// </summary>
    /// <param name="error">The exception representing the process error.</param>
    /// <param name="connectionPoint">The connection point through which the error is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation. </returns>
    Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint, string executionContextId);

    /// <summary>
    /// Logs the completion of a process through the specified connection point.
    /// </summary>
    /// <param name="force">Indicates whether the completion should be forced.</param>
    /// <param name="connectionPoint">The connection point through which the completion is logged.</param>
    /// <param name="executionContextId">The unique identifier for the execution context.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint, string executionContextId);
}
