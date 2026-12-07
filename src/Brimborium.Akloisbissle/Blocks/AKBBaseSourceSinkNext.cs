namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Implements a base class for result sinks that can process values, errors, and completion signals, and manage connections to next parameter sources.
/// </summary>
/// <typeparam name="TIn">The type of the input values.</typeparam>
/// <typeparam name="TOut">The type of the output values.</typeparam>
public abstract class AKBBaseSourceSinkNext<TIn, TOut>
    : AKBBaseSourceSink<TIn, TOut>
    , IAKBResultSinkNext<TOut> {
    public AKBBaseSourceSinkNext(
        string name,
        AKBBaseOptions? options = default
        ) : base(name, options) {
    }

    protected override Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextError(error, executionContext, cancellation);

    protected override Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextValue(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public virtual Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) => this.WriteDone(force, executionContext, cancellation);
}
