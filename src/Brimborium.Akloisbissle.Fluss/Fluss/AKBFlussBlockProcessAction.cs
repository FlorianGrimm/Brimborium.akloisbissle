namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussBlockProcessAction<TIn, TOut>
    : AKBFlussBlockProcess<TIn> {
    public readonly AKBFlussBlockConnecting<TOut> Next;
    private readonly Func<TIn, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextValue;
    private readonly Func<Exception, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextError;
    private readonly Func<bool, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextDone;

    public AKBFlussBlockProcessAction(
        Func<TIn, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> nextValue,
        Func<Exception, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task>? nextError,
        Func<bool, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task>? nextDone,
        string name,
        IAKBLogger? logger,
        AKBBlockOptions? blockOptions
        ) : base(name, logger, blockOptions) {
        this.Next = new AKBFlussBlockConnecting<TOut>($"{name}.Next", logger);
        this._NextValue = nextValue;
        this._NextError = nextError ?? ((error, next, context, token) => next.NextErrorAsync(error, context, token));
        this._NextDone = nextDone ?? ((force, next, context, token) => next.NextDoneAsync(force, context, token));
    }

    public override async Task HandleNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextValue(value, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }
    
    public override async Task HandleNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextError(error, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextDone(force, this.Next, executionContext, cancellation).ConfigureAwait(false);
    }
}
