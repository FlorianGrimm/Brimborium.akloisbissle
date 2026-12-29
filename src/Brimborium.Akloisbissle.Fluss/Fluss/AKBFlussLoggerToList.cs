namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Collects value, error, and completion log entries in memory.
/// </summary>
/// <remarks>Entries are timestamped with the configured time provider and stored in thread-safe chronological
/// order.</remarks>
public sealed class AKBFlussLoggerToList : IAKBFlussLogger {

    private readonly System.Threading.Lock _Lock = new();
    private readonly TimeProvider _TimeProvider;
    private readonly AKBFlussLoggerValueConverter _LoggerValueConverter;

    private readonly List<AKBLoggerItem> _Items = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBFlussLoggerToList"/> class with default values.
    /// </summary>
    public AKBFlussLoggerToList() : this(default, default) { }

    /// <summary>
    /// Initializes a new instance of the AKBLoggerToList class.
    /// </summary>
    /// <param name="timeProvider">The time provider used to obtain timestamps.</param>
    /// <param name="loggerValueConverter">The converter used to convert logged values.</param>
    public AKBFlussLoggerToList(System.TimeProvider? timeProvider, AKBFlussLoggerValueConverter? loggerValueConverter) {
        this._TimeProvider = timeProvider ?? System.TimeProvider.System;
        this._LoggerValueConverter = loggerValueConverter ?? AKBFlussLoggerValueConverter.GetInstance();
    }

    /// <summary>
    /// Gets the recorded logger items.
    /// </summary>
    /// <remarks>The returned list is independent of the internal item collection.</remarks>
    /// <returns>A new list containing the recorded logger items.</returns>
    public List<AKBLoggerItem> GetItems() {
        List<AKBLoggerItem> result;
        using (this._Lock.EnterScope()) {
            result = new List<AKBLoggerItem>(this._Items);
        }
        return result;
    }

    /// <inheritdoc/>
    public void LogValue<T>(T value, string connectionPointName, string executionContextId) {
        var at = this._TimeProvider.GetUtcNow();
        AKBLoggerItem item = new(
            at,
            AKBLoggerItemKind.Value,
            connectionPointName,
            this._LoggerValueConverter.ConvertToString<T>(value),
            default,
            executionContextId
            );
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
    }

    /// <inheritdoc/>
    public void LogError(System.Exception error, string connectionPointName, string executionContextId) {
        var at = this._TimeProvider.GetUtcNow();
        AKBLoggerItem item = new(
            at,
            AKBLoggerItemKind.Error,
            connectionPointName,
            default,
            error,
            executionContextId);
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
    }

    /// <inheritdoc/>
    public void LogDone(bool force,string connectionPointName, string executionContextId) {
        var at = this._TimeProvider.GetUtcNow();

        AKBLoggerItem item = new(
            at,
            AKBLoggerItemKind.Done,
            connectionPointName,
            (force ? "force" : ""),
            default,
            executionContextId);
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
    }
}

/// <summary>
/// Specifies the kind of item recorded by an AKB logger.
/// </summary>
public enum AKBLoggerItemKind {
    /// <summary>
    /// A value was logged.
    /// </summary>
    Value,

    /// <summary>
    /// An error was logged.
    /// </summary>
    Error,

    /// <summary>
    /// A completion event was logged.
    /// </summary>
    Done
}

/// <summary>
/// Represents a logged event associated with a connection point and execution context.
/// </summary>
/// <param name="At">The date and time when the event occurred.</param>
/// <param name="Kind">The kind of logged event.</param>
/// <param name="ConnectionPointName">The connection point associated with the event.</param>
/// <param name="Value">The optional value recorded for the event.</param>
/// <param name="Error">The optional exception associated with the event.</param>
/// <param name="ExecutionContextId">The identifier of the execution context associated with the event.</param>
public sealed record AKBLoggerItem(
    System.DateTimeOffset At,
    AKBLoggerItemKind Kind,
    string ConnectionPointName,
    string? Value,
    Exception? Error,
    string ExecutionContextId);