namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBLoggerToList : IAKBLogger {

    private readonly System.Threading.Lock _Lock = new();
    private readonly TimeProvider _TimeProvider;
    private readonly AKBLoggerValueConverter _LoggerValueConverter;

    private readonly List<AKBLoggerItem> _Items = new();

    public AKBLoggerToList() : this(default, default) { }

    public AKBLoggerToList(System.TimeProvider? timeProvider, AKBLoggerValueConverter? loggerValueConverter) {
        this._TimeProvider = timeProvider ?? System.TimeProvider.System;
        this._LoggerValueConverter = loggerValueConverter ?? AKBLoggerValueConverter.GetInstance();
    }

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

public enum AKBLoggerItemKind {
    Value,
    Error,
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