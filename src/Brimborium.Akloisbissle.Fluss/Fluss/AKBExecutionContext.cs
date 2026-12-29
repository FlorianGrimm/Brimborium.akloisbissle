namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Represents the execution context for AKB operations and delegates logging to an optional logger.
/// </summary>
public class AKBExecutionContext : IAKBFlussLogger, IDisposable {
    private readonly IAKBFlussLogger? _AkbLogger;
    private System.Threading.CancellationTokenSource? _ProcessCTS;

    public AKBExecutionContext(
        IAKBFlussLogger? akbLogger,
        string? contextId,
        System.Threading.CancellationTokenSource? processCTS
        ) {
        this._AkbLogger = akbLogger;

        if (contextId is { Length: > 0 }) {
            this.ContextId = contextId;
        } else {
            this.ContextId = System.Guid.NewGuid().ToString("N");
        }

        this._ProcessCTS = processCTS ?? new();
    }

    /// <summary>
    /// Gets the identifier for the execution context.
    /// </summary>
    public string ContextId { get; }

    public System.Threading.CancellationTokenSource ProcessCTS => this._ProcessCTS ?? throw new ObjectDisposedException(nameof(ProcessCTS));


    [DebuggerStepThrough]
    public void LogValue<T>(T value, string connectionPointName, string executionContextId) => this._AkbLogger?.LogValue(value, connectionPointName, executionContextId);

    [DebuggerStepThrough]
    public void LogError(Exception error, string connectionPointName, string executionContextId) => this._AkbLogger?.LogError(error, connectionPointName, executionContextId);

    [DebuggerStepThrough]
    public void LogDone(bool force, string connectionPointName, string executionContextId) => this._AkbLogger?.LogDone(force, connectionPointName, executionContextId);

    public void Dispose() {
        using (var cts = this._ProcessCTS) {
            this._ProcessCTS = null;
        }
    }
}
