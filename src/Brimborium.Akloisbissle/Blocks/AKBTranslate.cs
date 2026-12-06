namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Transforms values, errors, and completion signals between input and output types.
/// </summary>
/// <typeparam name="TIn">The input value type.</typeparam>
/// <typeparam name="TOut">The output value type.</typeparam>
public sealed class AKBTranslate<TIn, TOut>
    : AKBBaseSourceSinkNext<TIn, TOut> {
    private readonly Func<TIn, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task> _TranslateValue;
    private readonly Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? _TranslateError;
    private readonly Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? _TranslateDone;

    public AKBTranslate(
        Func<TIn, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task> translateValue,
        Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateError,
        Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateDone,
        string name
        ) : base(default, name) {
        this._TranslateValue = translateValue;
        this._TranslateError = translateError;
        this._TranslateDone = translateDone;
    }

    protected override async Task ProcessValueInner(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        try {
            await executionContext.LogProcessValue(value, this).ConfigureAwait(false);
            await this._TranslateValue(value, this, executionContext, cancellation).ConfigureAwait(false);
        } catch (Exception error) {
            await this.ProcessError(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected override async Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._TranslateError != null) {
            await executionContext.LogProcessError(error, this).ConfigureAwait(false);
            await this._TranslateError(error, this, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await base.WriteError(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._TranslateDone is { } translateDone) {
            try {
                await executionContext.LogProcessDone(force, this).ConfigureAwait(false);
                await translateDone(force, this, executionContext, cancellation).ConfigureAwait(false);
            } catch (System.Exception error) {
                await this.ProcessError(error, executionContext, cancellation).ConfigureAwait(false);
            }
        } else {
            await base.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }
}