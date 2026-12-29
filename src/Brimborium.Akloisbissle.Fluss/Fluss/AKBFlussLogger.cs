namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Provides methods for reporting values, errors, and completion events from an Akloisbissle execution.
/// </summary>
public interface IAKBFlussLogger
{
    /// <summary>
    /// Records a value associated with a connection point and execution context.
    /// </summary>
    /// <typeparam name="T">The type of the value to record.</typeparam>
    /// <param name="value">The value to record.</param>
    /// <param name="connectionPointName">The name of the connection point that produced or received the value.</param>
    /// <param name="executionContextId">The identifier of the execution context associated with the value.</param>
    void LogValue<T>(T value, string connectionPointName, string executionContextId);

    /// <summary>
    /// Records an error associated with a connection point and execution context.
    /// </summary>
    /// <param name="error">The exception that occurred.</param>
    /// <param name="connectionPointName">The name of the connection point where the error occurred.</param>
    /// <param name="executionContextId">The identifier of the execution context associated with the error.</param>
    void LogError(System.Exception error, string connectionPointName, string executionContextId);

    /// <summary>
    /// Records that processing has completed.
    /// </summary>
    /// <param name="force">Whether completion should be recorded even if the normal completion conditions are not met.</param>
    /// <param name="connectionPointName">The name of the connection point that completed.</param>
    /// <param name="executionContextId">The identifier of the execution context associated with the completion.</param>
    void LogDone(bool force, string connectionPointName, string executionContextId);
}

/// <summary>
/// Publishes log entries to multiple configured loggers.
/// </summary>
public sealed class AKBFlussLoggerPublish : IAKBFlussLogger {
    /// <summary>
    /// Gets or sets the loggers used by the application.
    /// </summary>
    public IAKBFlussLogger[] ListLogger;

    /// <summary>
    /// Initializes a new instance of the AKBLoggerPublish class with the specified loggers.
    /// </summary>
    /// <param name="listLogger">The loggers to publish.</param>
    public AKBFlussLoggerPublish(IEnumerable<IAKBFlussLogger> listLogger) {
        this.ListLogger = listLogger.ToArray();
    }

    public void LogValue<T>(T value, string connectionPointName, string executionContextId) {
        foreach (var logger in this.ListLogger) {
            logger.LogValue(value, connectionPointName, executionContextId);
        }
    }

    public void LogError(System.Exception error, string connectionPointName, string executionContextId) {
        foreach (var logger in this.ListLogger) {
            logger.LogError(error, connectionPointName, executionContextId);
        }
    }

    public void LogDone(bool force, string connectionPointName, string executionContextId) {
        foreach (var logger in this.ListLogger) {
            logger.LogDone(force, connectionPointName, executionContextId);
        }
    }
}
