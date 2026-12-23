namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Provides the base representation for a connection between flow sources and targets.
/// </summary>
public abstract class AKBConnectionBase {
    /// <summary>
    /// 
    /// </summary>
    protected AKBConnectionBase() { }

    protected bool _IsDone;

    /// <summary>
    /// Gets a value indicating whether the operation is complete.
    /// </summary>
    public bool IsDone => this._IsDone;

    /// <summary>
    /// Linked List to Source
    /// </summary>
    internal protected AKBConnectionBase? NextSourceConnection;

    /// <summary>
    /// Linked List to Target
    /// </summary>
    internal protected AKBConnectionBase? NextTargetConnection;

    /// <summary>
    /// Linked List to Source
    /// </summary>
    public AKBConnectionBase? GetNextSourceConnection() => this.NextSourceConnection;

    /// <summary>
    /// Linked List to Target
    /// </summary>
    public AKBConnectionBase? GetNextTargetConnection() => this.NextTargetConnection;
}

/// <summary>
/// Connects a source flow plug to a typed target flow plug and forwards values, errors, and completion.
/// </summary>
/// <typeparam name="TValue">The type of values forwarded through the connection.</typeparam>
public sealed class AKBConnection<TValue>
    : AKBConnectionBase
    , IAKBProcess<TValue>
    , IAKBProcessReceiver<TValue> {
    /// <summary>
    /// Source Plug
    /// </summary>
    public readonly AKBFlussPlugBase Source;

    /// <summary>
    /// Target Plug
    /// </summary>
    public readonly AKBFlussPlugProcessReceiver<TValue> Target;

    /// <summary>
    /// Initializes a new connection between a source and target flow plug.
    /// </summary>
    /// <param name="source">The source flow plug.</param>
    /// <param name="target">The target flow plug.</param>
    public AKBConnection(
        AKBFlussPlugBase source,
        AKBFlussPlugProcessReceiver<TValue> target
        ) {
        this.Source = source;
        this.Target = target;
    }

    /// <inheritdoc/>
    public Task OnNextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextValueAsync(value, executionContext, cancellation);

    /// <inheritdoc/>
    public async Task NextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            // skip
        } else {
            await this.Target.OnNextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public Task OnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextErrorAsync(error, executionContext, cancellation);

    /// <inheritdoc/>
    public async Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Target.OnNextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task OnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextDoneAsync(force, executionContext, cancellation);

    /// <inheritdoc/>
    public async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            // skip
        } else {
            this._IsDone = true;
            await this.Target.OnNextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }
}
