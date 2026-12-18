namespace Brimborium.Akloisbissle.Fluss;

public interface IAKBLogger {
    void LogValue<T>(T value, string connectionPointName, string executionContextId);
    void LogError(System.Exception error, string connectionPointName, string conexecutionContextIdtextId);
    void LogDone(bool force, string connectionPointName, string executionContextId);
}

public sealed class AKBLoggerPublish : IAKBLogger {
    public IAKBLogger[] ListLogger;

    public AKBLoggerPublish(IEnumerable<IAKBLogger> listLogger) {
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
