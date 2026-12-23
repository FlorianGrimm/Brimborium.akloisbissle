namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Represents the execution context for AKB operations and delegates logging to an optional logger.
/// </summary>
public class AKBExecutionContext : IAKBLogger {
    private readonly IAKBLogger? _AkbLogger;

    public AKBExecutionContext(
        IAKBLogger? akbLogger,
        string? contextId
        ) {
        if (contextId is { Length: > 0 }) {
            this.ContextId = contextId;
        } else {
            this.ContextId = System.Guid.NewGuid().ToString("N");
        }

        this._AkbLogger = akbLogger;
    }

    /// <summary>
    /// Gets the identifier for the execution context.
    /// </summary>
    public string ContextId { get; }

    [DebuggerStepThrough]
    public void LogValue<T>(T value, string connectionPointName, string executionContextId) => this._AkbLogger?.LogValue(value, connectionPointName, executionContextId);

    [DebuggerStepThrough]
    public void LogError(Exception error, string connectionPointName, string executionContextId) => this._AkbLogger?.LogError(error, connectionPointName, executionContextId);

    [DebuggerStepThrough]
    public void LogDone(bool force, string connectionPointName, string executionContextId) => this._AkbLogger?.LogDone(force, connectionPointName, executionContextId);
}
