namespace Brimborium.Akloisbissle;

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

    public Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint) {
        AKBLoggerItem item = new(
            this._TimeProvider.GetLocalNow(),
            AKBLoggerItemKind.ProcessValue,
            connectionPoint.GetName(),
            this._LoggerValueConverter.ConvertToString<T>(value),
            default
            );
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
        return Task.CompletedTask;
    }

    public Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint) {
        AKBLoggerItem item = new(
            this._TimeProvider.GetLocalNow(),
            AKBLoggerItemKind.ProcessError,
            connectionPoint.GetName(),
            default,
            error);
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
        return Task.CompletedTask;
    }

    public Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint) {
        AKBLoggerItem item = new(
            this._TimeProvider.GetLocalNow(),
            AKBLoggerItemKind.ProcessDone,
            connectionPoint.GetName(),
            (force ? "force" : ""),
            default);
        using (this._Lock.EnterScope()) { this._Items.Add(item); }
        return Task.CompletedTask;
    }
}

public enum AKBLoggerItemKind { ProcessValue, ProcessError, ProcessDone }

public sealed record AKBLoggerItem(
    System.DateTimeOffset At,
    AKBLoggerItemKind Kind,
    string ConnectionPoint,
    string? Value,
    Exception? Error);