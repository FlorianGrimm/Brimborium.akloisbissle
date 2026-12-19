namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Processes values, errors, and completion signals and forwards them to a downstream connection.
/// </summary>
/// <typeparam name="TIn">The type of values handled by the process.</typeparam>
/// <typeparam name="TOut">The type of values forwarded to the downstream connection.</typeparam>
public sealed class AKBFlussBlockProcessAction<TIn, TOut>
    : AKBFlussBlockProcess<TIn> {
    public readonly AKBFlussBlockConnect<TOut> Next;
    private readonly Func<TIn, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextValue;
    private readonly Func<Exception, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextError;
    private readonly Func<bool, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextDone;

    /// <summary>
    /// Initializes a process action with handlers for values, errors, completion, and downstream processing.
    /// </summary>
    /// <param name="nextValue">Handles an incoming value and sends it to the downstream process connection.</param>
    /// <param name="nextError">Handles an exception and forwards it to the downstream process connection, or uses the default forwarding
    /// behavior when null.</param>
    /// <param name="nextDone">Handles completion and forwards the completion state to the downstream process connection, or uses the default
    /// forwarding behavior when null.</param>
    /// <param name="name">The name used to identify the block and its downstream connection.</param>
    /// <param name="blockLogger">The logger used by the block.</param>
    /// <param name="blockOptions">The options that configure the block.</param>
    public AKBFlussBlockProcessAction(
        Func<TIn, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> nextValue,
        Func<Exception, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task>? nextError,
        Func<bool, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task>? nextDone,
        string name,
        AKBBlockLogger? blockLogger,
        AKBBlockOptions? blockOptions
        ) : base(name, blockLogger, blockOptions) {
        this.Next = new AKBFlussBlockConnect<TOut>($"{name}.Next", blockLogger);
        this._NextValue = nextValue;
        this._NextError = nextError ?? ((error, next, context, token) => next.NextErrorAsync(error, context, token));
        this._NextDone = nextDone ?? ((force, next, context, token) => next.NextDoneAsync(force, context, token));
    }

    /// <inheritdoc/>
    public override async Task HandleNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextValue(value, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextError(error, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextDone(force, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }
}
