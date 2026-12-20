namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// 
/// </summary>
public sealed class AKBBlockLogger : IAKBLogger {
    private readonly ILogger? _MSLogger;
    private readonly IAKBLogger? _AKBLogger;

    public AKBBlockLogger(
        ILogger? MSLogger = default,
        IAKBLogger? AKBLogger = default
        ) {
        this._MSLogger = MSLogger;
        this._AKBLogger = AKBLogger;
    }

    public void LogValue<T>(T value, string connectionPointName, string executionContextId) {
        this._AKBLogger?.LogValue(value, connectionPointName, executionContextId);
    }

    public void LogError(Exception error, string connectionPointName, string executionContextId) {
        this._AKBLogger?.LogError(error, connectionPointName, executionContextId);
    }

    public void LogDone(bool force, string connectionPointName, string executionContextId) {
        this._AKBLogger?.LogDone(force, connectionPointName, executionContextId);
    }
}
public static partial class AKBBlockLoggerExtensions {

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Value:{value}; ConnectionPointName:{connectionPointName}; ExecutionContextId:{executionContextId}")]
    public static partial void LogValue<T>(ILogger logger, T value, string connectionPointName, string executionContextId);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Error; ConnectionPointName:{connectionPointName}; ExecutionContextId:{executionContextId}")]
    public static partial void LogError(ILogger logger, Exception error, string connectionPointName, string executionContextId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Force:{force}; ConnectionPointName:{connectionPointName}; ExecutionContextId:{executionContextId}")]
    public static partial void LogDone(ILogger logger, bool force, string connectionPointName, string executionContextId);
}
