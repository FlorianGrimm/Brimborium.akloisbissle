namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// AKBFlussProcessFuncTInTOut
/// </summary>
/// <typeparam name="TIn"></typeparam>
/// <typeparam name="TOut"></typeparam>
public sealed class AKBFlussProcessFunc<TIn, TOut>
    : AKBFlussProcess<TIn> {
    public readonly AKBFlussProcessSource<TOut> Next;
    private readonly Func<IAKBFlussProcess<TOut>, TIn, AKBExecutionContext, CancellationToken, Task> _OnValue;
    private readonly Func<IAKBFlussProcess<TOut>, Exception, AKBExecutionContext, CancellationToken, Task>? _OnError;
    private readonly Func<IAKBFlussProcess<TOut>, AKBExecutionContext, CancellationToken, Task>? _OnDone;
    private readonly Func<IAKBFlussProcess<TOut>, CancellationToken, Task>? _OnFinish;

    public AKBFlussProcessFunc(
        string name,
        AKBBlockLogger blockLogger,
        Func<IAKBFlussProcess<TOut> /*next*/, TIn /*value*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/> onValue,
        Func<IAKBFlussProcess<TOut> /*next*/, Exception /*error*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onError,
        Func<IAKBFlussProcess<TOut> /*next*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation*/, Task /*async result*/>? onDone,
        Func<IAKBFlussProcess<TOut> /*next*/, CancellationToken /*cancellation*/, Task /*async result*/>? onFinish
        ) : base(name, blockLogger) {
        this.Next = new($"{name}.{nameof(Next)}", blockLogger, null);
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
        this._OnFinish = onFinish;
    }

    public override async Task HandleProcessValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._OnValue(this.Next, value, executionContext, cancellation).ConfigureAwait(false);
    }

    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnError is { } onNextError) {
            await onNextError(this.Next, error, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.Next.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnDone is { } onDone) {
            await onDone(this.Next, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.Next.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessFinishAsync(CancellationToken cancellation) {
        if (this._OnFinish is { } onFinish) {
            await onFinish(this.Next, cancellation).ConfigureAwait(false);
        }
    }
}

