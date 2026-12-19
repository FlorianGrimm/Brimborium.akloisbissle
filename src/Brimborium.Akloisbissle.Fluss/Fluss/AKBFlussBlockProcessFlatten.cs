namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussBlockProcessFlatten<TIn, TOut>
        : AKBFlussBlockProcess<List<TIn>> {
    public readonly AKBFlussBlockConnect<TOut> Next;
    private readonly Func<TIn, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextValue;
    private readonly Func<Exception, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextError;
    private readonly Func<bool, IAKBFlussBlockProcessConnectSource<TOut>, AKBExecutionContext, CancellationToken, Task> _NextDone;
    public AKBFlussBlockProcessFlatten(
        Func<TIn, IAKBFlussBlockProcess<TOut>, AKBExecutionContext, CancellationToken, Task> nextValue,
        Func<Exception, IAKBFlussBlockProcess<TOut>, AKBExecutionContext, CancellationToken, Task>? nextError,
        Func<bool, IAKBFlussBlockProcess<TOut>, AKBExecutionContext, CancellationToken, Task>? nextDone,
        string name,
        AKBBlockLogger? blockLogger,
        AKBBlockOptions? blockOptions
        ) : base(name, blockLogger, (blockOptions ?? AKBBlockOptions.Default).EnsureMinimumMaxDOP(1)) {
        this.Next = new AKBFlussBlockConnect<TOut>($"{name}.Next", blockLogger);
        this._NextValue = nextValue;
        this._NextError = nextError ?? ((error, next, context, token) => next.NextErrorAsync(error, context, token));
        this._NextDone = nextDone ?? ((force, next, context, token) => next.NextDoneAsync(force, context, token));
    }

    public override async Task HandleNextValueAsync(List<TIn> value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await using (AKBFlussBlockInterceptDone<TOut> next = new(
            this.Next,
            $"{this.Name}.Foreach", this.BlockLogger)) {

            foreach (var item in value) {
                try {
                    await this._NextValue(item, this.Next, executionContext, cancellation).ConfigureAwait(false);
                    if (next.GetIsDone()) {
                        break;
                    }
                } catch (System.Exception error) {
                    await this._NextError(error, this.Next, executionContext, cancellation).ConfigureAwait(false);
                }
            }

            await this._NextDone(false, this.Next, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override Task HandleNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this._NextError(error, this.Next, executionContext, cancellation);

    public override Task HandleNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this._NextDone(force, this.Next, executionContext, cancellation);
}
