namespace Brimborium.Akloisbissle;

/// <summary>
/// Handles input, error and termination
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IAKBConnectionPoint {
    /// <summary>
    /// Get the name
    /// </summary>
    /// <returns>the name.</returns>
    string GetName();
}

/// <summary>
/// Provides the execution context for all operations.
/// </summary>
public interface IAKBExecutionContext {
    /// <summary>
    /// Logs a process value through the specified connection point.
    /// </summary>
    /// <typeparam name="T">The type of the process value.</typeparam>
    /// <param name="value">The process value to log.</param>
    /// <param name="connectionPoint">The connection point through which the value is logged.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint);

    /// <summary>
    /// Logs a process error through the specified connection point.
    /// </summary>
    /// <param name="error">The exception representing the process error.</param>
    /// <param name="connectionPoint">The connection point through which the error is logged.</param>
    /// <returns>A task that represents the asynchronous logging operation. </returns>
    Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint);

    /// <summary>
    /// Logs the completion of a process through the specified connection point.
    /// </summary>
    /// <param name="force">Indicates whether the completion should be forced.</param>
    /// <param name="connectionPoint">The connection point through which the completion is logged.</param>
    /// <returns>A task that represents the asynchronous logging operation.</returns>
    Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint);

    /// <summary>
    /// Gets the unique identifier for the execution context.
    /// </summary>
    string ExecutionContextId { get; }
}

public class AKBExecutionContext : IAKBExecutionContext {
    private readonly IAKBLogger? _Logger;
    private readonly string _ExecutionContextId;


    public AKBExecutionContext(
        IAKBLogger? logger
        ) {
        this._Logger = logger;
        this._ExecutionContextId = Guid.NewGuid().ToString();
    }

    /// <inheritdoc />
    public string ExecutionContextId => this._ExecutionContextId;

    /// <inheritdoc />
    public Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessValue(value, connectionPoint, this._ExecutionContextId);
        } else {
           return Task.CompletedTask;
        }
    }

    /// <inheritdoc />
    public Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessError(error, connectionPoint, this._ExecutionContextId);
        } else {
            return Task.CompletedTask;
        }
    }

    /// <inheritdoc />
    public Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessDone(force, connectionPoint, this._ExecutionContextId);
        } else {
            return Task.CompletedTask;
        }
    }
}
