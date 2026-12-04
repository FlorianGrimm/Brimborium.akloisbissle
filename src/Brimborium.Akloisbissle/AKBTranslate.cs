namespace Brimborium.Akloisbissle;

public class AKBTranslate<TIn, TOut>
    : AKBBaseResultSink<TOut>
    , IAKBResultSink<TOut>
    , IAKBResultSinkNext<TOut>
    , IAKBParameterSource<TIn> {
    private readonly Func<TIn, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task> _TranslateValue;
    private readonly Func<Exception, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task>? _TranslateError;
    private readonly Func<bool, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task>? _TranslateDone;

    public AKBTranslate(
        Func<TIn, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task> translateValue,
        Func<Exception, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task>? translateError,
        Func<bool, IAKBResultSinkNext<TOut>, IAKBExecutionContext, CancellationToken, Task>? translateDone,
        string name
        ) : base(name) {
        this._TranslateValue = translateValue;
        this._TranslateError = translateError;
        this._TranslateDone = translateDone;
    }

    IDisposable IAKBResultSink<TOut>.ConnectTo(IAKBParameterSource<TOut> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<TOut>(this, nextParameterSource));

    bool IAKBResultSink<TOut>.GetResultSinkIsConnected() => this.HandleGetIsConnected();


    bool IAKBParameterSource<TIn>.GetIsDone() => this.IsDone;

    private AKBConnection<TIn>? _Connection;

    void IAKBParameterSource<TIn>.OnConnected(AKBConnection<TIn> connection) => AKBConnection<TIn>.HandleOnConnected(ref this._Connection, connection);

    void IAKBParameterSource<TIn>.OnDisconnected(AKBConnection<TIn> connection) => AKBConnection<TIn>.HandleOnDisconnected(ref this._Connection, connection);

    bool IAKBParameterSource<TIn>.GetParameterSourceIsConnected() => AKBConnection<TIn>.GetIsConnected(ref this._Connection);

    async Task IAKBParameterSourceProcess<TIn>.ProcessValue(TIn value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        try {
            await executionContext.LogProcessValue(value, this).ConfigureAwait(false);
            await this._TranslateValue(value, this, executionContext, cancellation);
        } catch (Exception error) {
            await ((IAKBParameterSourceProcess<TIn>)this).ProcessError(error, executionContext, cancellation);
        }
    }

    async Task IAKBParameterSourceProcess<TIn>.ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._TranslateError != null) {
            await executionContext.LogProcessError(error, this).ConfigureAwait(false);
            await this._TranslateError(error, this, executionContext, cancellation);
        } else {
            await base.WriteError(error, executionContext, cancellation);
        }
    }

    async Task IAKBParameterSourceProcess<TIn>.ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._TranslateDone is { } translateDone) {
            try {
                await executionContext.LogProcessDone(force, this).ConfigureAwait(false);
                await translateDone(force, this, executionContext, cancellation);
            } catch (System.Exception error) {
                await ((IAKBParameterSourceProcess<TIn>)this).ProcessError(error, executionContext, cancellation);
            }
        } else {
            await base.WriteDone(force, executionContext, cancellation);
        }
    }


    /// <inheritdoc/>
    public Task NextValue(TOut value, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => base.WriteValue(value, executionContext, cancellation);

    /// <Writes an error to the execution context.The exception to write.The execution context for the error.A token that cancels the operation.A task that represents the asynchronous write operation.
    public Task NextError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => base.WriteError(error, executionContext, cancellation);

    /// <inheritdoc/>
    public Task NextDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation)
        => base.WriteDone(force, executionContext, cancellation);

}