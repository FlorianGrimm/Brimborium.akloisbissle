namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussIf<TIn, TOut>
    : AKBFlussPlugBase<TIn, TOut> {
    public readonly AKBFlussPlug<TOut> NextTrue;
    public readonly AKBConnection<TOut> ConnectTrue;

    public readonly AKBFlussPlug<TOut> NextFalse;
    public readonly AKBConnection<TOut> ConnectFalse;

    private readonly Func<TIn, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task> _FnHandleOnValue;
    private readonly Func<Exception, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? _FnHandleOnError;
    private readonly Func<bool, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? _FnHandleOnDone;

    public AKBFlussIf(
        Func<TIn, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task> fnHandleOnValue,
        Func<System.Exception, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? fnHandleOnError,
        Func<bool, AKBExecutionContext, AKBFlussIfNext<TOut>, CancellationToken, Task>? fnHandleOnDone,
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger, options) {
        this._FnHandleOnValue = fnHandleOnValue;
        this._FnHandleOnError = fnHandleOnError;
        this._FnHandleOnDone = fnHandleOnDone;

        this.NextTrue = new($"{name}.True", blockLogger, AKBFlussPlugOptions.Zero);
        //this.ConnectTrue = this.Connect(this.NextTrue);
        this.ConnectTrue = default!;
#warning HERE
        this.NextFalse = new($"{name}.False", blockLogger, AKBFlussPlugOptions.Zero);
        //this.ConnectFalse = this.Connect(this.NextFalse);
        this.ConnectFalse = default!;
    }

    public override async Task HandleOnNextValueAsync(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._FnHandleOnValue(
            value,
            executionContext,
            new AKBFlussIfNext<TOut>(this.ConnectTrue, this.ConnectFalse),
            cancellation).ConfigureAwait(false);
    }

    public override async Task HandleOnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._FnHandleOnError is { } fnHandleOnError) {
            await fnHandleOnError(
                error,
                executionContext,
                new AKBFlussIfNext<TOut>(this.ConnectTrue, this.ConnectFalse),
                cancellation).ConfigureAwait(false);
        } else {
            await this.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override async Task HandleOnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._FnHandleOnDone is { } fnHandleOnDone) {
            await fnHandleOnDone(
                force,
                executionContext,
                new AKBFlussIfNext<TOut>(this.ConnectTrue, this.ConnectFalse),
                cancellation).ConfigureAwait(false);
        } else {
            await this.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }
}

public readonly record struct AKBFlussIfNext<TOut>(
    IAKBProcess<TOut> NextTrue,
    IAKBProcess<TOut> NextFalse
    );