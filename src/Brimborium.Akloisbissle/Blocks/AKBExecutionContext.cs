namespace Brimborium.Akloisbissle.Blocks;
/*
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
*/

public class AKBExecutionContext {
    private readonly IAKBLogger[]? _ListLogger;
    private readonly TimeProvider _TimeProvider;
    private readonly string _ExecutionContextId;


    public AKBExecutionContext(
        IEnumerable<IAKBLogger>? listLogger = default,
        System.TimeProvider? timeProvider = default
        ) {
        this._ListLogger = listLogger?.ToArray() ?? Array.Empty<IAKBLogger>();
        this._TimeProvider = timeProvider ?? System.TimeProvider.System;
        this._ExecutionContextId = Guid.NewGuid().ToString();
        this.StartTime = DateTimeOffset.UnixEpoch;
        this.LastProcessValueTime = DateTimeOffset.UnixEpoch;
    }

    public AKBCollectionDisposable CollectionDisposable = new();

    public DateTimeOffset StartTime { get; set; }

    public DateTimeOffset LastProcessValueTime { get; set; }

    /// <inheritdoc />
    public string ExecutionContextId => this._ExecutionContextId;

    /// <inheritdoc />
    public async Task LogProcessValue<T>(T value, IAKBConnectionPoint connectionPoint) {
        if (this._ListLogger is { Length: > 0 } listlogger) {
            var at = this._TimeProvider.GetUtcNow();
            foreach (var logger in listlogger) {
                await logger.LogProcessValue(at, value, connectionPoint, this._ExecutionContextId).ConfigureAwait(false);
            }
        }
    }

    /// <inheritdoc />
    public async Task LogProcessError(Exception error, IAKBConnectionPoint connectionPoint) {
        if (this._ListLogger is { Length: > 0 } listlogger) {
            var at = this._TimeProvider.GetUtcNow();
            foreach (var logger in listlogger) {
                // TODO: pass now to logger.LogProcessError as at
                await logger.LogProcessError(at, error, connectionPoint, this._ExecutionContextId).ConfigureAwait(false);
            }
        }
    }

    /// <inheritdoc />
    public async Task LogProcessDone(bool force, IAKBConnectionPoint connectionPoint) {
        if (this._ListLogger is { Length: > 0 } listlogger) {
            var at = this._TimeProvider.GetUtcNow();
            foreach (var logger in listlogger) {
                await logger.LogProcessDone(at, force, connectionPoint, this._ExecutionContextId).ConfigureAwait(false);
            }
        }
    }
}
