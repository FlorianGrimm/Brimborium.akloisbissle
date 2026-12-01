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
public interface IAKBExecutionContext: IAKBLogger {
}

public class AKBExecutionContext : IAKBExecutionContext {
    private readonly IAKBLogger? _Logger;

    public AKBExecutionContext(
        IAKBLogger? logger
        ) {
        this._Logger = logger;
    }

    public Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessValue(value, connectionPoint);
        } else {
           return Task.CompletedTask;
        }
    }

    public Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessError(error, connectionPoint);
        } else {
            return Task.CompletedTask;
        }
    }

    public Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint) {
        if (this._Logger is { } logger) {
            return logger.LogProcessDone(force, connectionPoint);
        } else {
            return Task.CompletedTask;
        }
    }
}
