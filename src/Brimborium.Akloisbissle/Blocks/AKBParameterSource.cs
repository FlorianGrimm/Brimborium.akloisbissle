namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides a named parameter source that processes values, errors, and completion signals.
/// </summary>
/// <typeparam name="T">The type of values supplied by the parameter source.</typeparam>
public sealed class AKBParameterSource<T>
    : AKBBaseParameterSource<T>
    , IAKBNextBlock<T> {
    private readonly Func<T, AKBExecutionContext, CancellationToken, Task> _OnValue;
    private readonly Func<Exception, AKBExecutionContext, CancellationToken, Task> _OnError;
    private readonly Func<bool, AKBExecutionContext, CancellationToken, Task> _OnDone;

    public AKBParameterSource(
        string name,
        Func<T, AKBExecutionContext, CancellationToken, Task> onValue,
        Func<Exception, AKBExecutionContext, CancellationToken, Task> onError,
        Func<bool, AKBExecutionContext, CancellationToken, Task> onDone,
        AKBBaseOptions? options = default
        ) : base(name, options) {
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
    }

    protected override async Task ProcessValueInner(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        try {
            await this._OnValue(value, executionContext, cancellation).ConfigureAwait(false);
        } catch (Exception error) {
            await this.ProcessError(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected override async Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._OnError(error, executionContext, cancellation).ConfigureAwait(false);
    }

    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._OnDone(force, executionContext, cancellation).ConfigureAwait(false);
    }

    Task IAKBNextBlock<T>.NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.ProcessValue(value, executionContext, cancellation);

    Task IAKBNextBlock<T>.NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.ProcessError(error, executionContext, cancellation);

    Task IAKBNextBlock<T>.NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.ProcessDone(force, executionContext, cancellation);
}
