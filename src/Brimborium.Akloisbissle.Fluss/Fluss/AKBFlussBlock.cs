namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussBlock {
    protected AKBFlussBlock(
        string name,
        AKBBlockLogger blockLogger
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
    }

    protected string Name;
    protected AKBBlockLogger BlockLogger;
}

public abstract class AKBFlussBlock<TValue>
    : AKBFlussBlock
    , IAKBProcessReceiver<TValue> {

    protected AKBFlussBlock(
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger) {
    }

    public abstract Task OnNextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation);

    public abstract Task OnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation);

    public abstract Task OnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation);
}