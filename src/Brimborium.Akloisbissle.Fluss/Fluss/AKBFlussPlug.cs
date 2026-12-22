namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussPlug<TValue>
    : AKBFlussPlugBase<TValue, TValue> {

    public AKBFlussPlug(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger, options) {
    }

    // IAKBProcessReceiver<TValue>

    public override async Task HandleOnNextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleOnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleOnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
    }
}
