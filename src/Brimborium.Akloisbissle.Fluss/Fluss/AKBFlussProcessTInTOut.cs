namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// AKBFlussProcessTInTOut
/// </summary>
/// <typeparam name="TIn"></typeparam>
/// <typeparam name="TOut"></typeparam>
public abstract class AKBFlussProcess<TIn, TOut>
    : AKBFlussProcess<TIn> {
    public readonly AKBFlussProcessSource<TOut> Next;

    /// <summary>
    /// /
    /// </summary>
    /// <param name="name"></param>
    /// <param name="blockLogger"></param>
    public AKBFlussProcess(
        string name,
        AKBBlockLogger blockLogger
        ) : base(name, blockLogger) {
        this.Next = new($"{name}.{nameof(Next)}", blockLogger, null);
    }

    public override Task HandleProcessValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return Task.CompletedTask;
    }

    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
    }

    public override Task HandleProcessFinishAsync(CancellationToken cancellation) {
        return Task.CompletedTask;
    }
}

