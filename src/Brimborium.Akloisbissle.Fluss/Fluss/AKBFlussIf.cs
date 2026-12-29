namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussIf<TIn, TOut>
    : AKBFlussProcess<TIn> {
    public readonly AKBFlussProcessSource<TOut> NextTrue;
    public readonly AKBFlussProcessSource<TOut> NextFalse;

    private readonly Func<TIn, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task> _FnHandleOnValue;
    private readonly Func<Exception, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? _FnHandleOnError;
    private readonly Func<AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? _FnHandleOnDone;
    private readonly Func<AKBFlussIfNext<TOut>, CancellationToken, Task>? _FnHandleOnFinish;

    public AKBFlussIf(
        string name,
        AKBBlockLogger blockLogger,
        Func<TIn, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task> fnHandleOnValue,
        Func<System.Exception, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? fnHandleOnError,
        Func<AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? fnHandleOnDone,
        Func<AKBFlussIfNext<TOut>, CancellationToken, Task>? fnHandleOnFinish
        ) : base(name, blockLogger) {
        this._FnHandleOnValue = fnHandleOnValue;
        this._FnHandleOnError = fnHandleOnError;
        this._FnHandleOnDone = fnHandleOnDone;
        this._FnHandleOnFinish = fnHandleOnFinish;
        this.NextTrue = new($"{name}.True", blockLogger, default);
        this.NextFalse = new($"{name}.False", blockLogger, default);
    }

    public override async Task HandleProcessValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._FnHandleOnValue(
            value,
            executionContext,
            new AKBFlussIfNext<TOut>(this.NextTrue, this.NextFalse),
            cancellation).ConfigureAwait(false);
    }

    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._FnHandleOnError is { } fnHandleOnError) {
            await fnHandleOnError(
                error,
                executionContext,
            new AKBFlussIfNext<TOut>(this.NextTrue, this.NextFalse),
                cancellation).ConfigureAwait(false);
        } else {
            await this.NextTrue.ProcessErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._FnHandleOnDone is { } fnHandleOnDone) {
            await fnHandleOnDone(
                executionContext,
                new AKBFlussIfNext<TOut>(this.NextTrue, this.NextFalse),
                cancellation).ConfigureAwait(false);
        } else {
            await Task.WhenAll(
                this.NextTrue.ProcessDoneAsync(executionContext, cancellation),
                this.NextFalse.ProcessDoneAsync(executionContext, cancellation)
                ).ConfigureAwait(false);
        }
    }

    public override async Task HandleProcessFinishAsync(CancellationToken cancellation) {
        await this.NextTrue.ProcessFinishAsync(cancellation).ConfigureAwait(false);
        await this.NextFalse.ProcessFinishAsync(cancellation).ConfigureAwait(false);
    }
}

public readonly record struct AKBFlussIfNext<TOut>(
    IAKBFlussProcess<TOut> NextTrue,
    IAKBFlussProcess<TOut> NextFalse
    );