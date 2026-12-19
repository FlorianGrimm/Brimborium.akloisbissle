namespace Brimborium.Akloisbissle.Fluss;


public sealed class AKBConnection<TOut>
    : IAKBConnection<TOut> {
    public AKBFlussBlockConnect<TOut> Source { get; }
    public IAKBFlussBlockProcess<TOut> NextBlock { get; }

    private bool _IsDisposed;
    private bool _IsDone;

    public AKBConnection(
        AKBFlussBlockConnect<TOut> source,
        IAKBFlussBlockProcess<TOut> nextBlock) {
        this.Source = source;
        this.NextBlock = nextBlock;
    }


    public async ValueTask DisposeAsync() {
        if (this._IsDisposed) {
            return;
        } else {
            this._IsDone = this._IsDisposed = true;
            await this.Source.DisconnectAsync(this);
        }
    }

    public bool GetIsDone() => this._IsDisposed;

    public Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDisposed || this._IsDone) {
            throw new AKBAlreadyDoneException();
        } else {
            return this.NextBlock.NextValueAsync(value, executionContext, cancellation);
        }
    }

    public Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDisposed) {
            return Task.CompletedTask;
        } else {
            return this.NextBlock.NextErrorAsync(error, executionContext, cancellation);
        }
    }

    public async Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDisposed) {
            //
        } else {
            await this.NextBlock.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
            this._IsDone = true;
        }
    }

    /* IAKBConnection<TOut> */

    private IAKBConnection<TOut>? _AKBConnectionNext;
    IAKBConnection<TOut>? IAKBConnection<TOut>.GetNext() { return this._AKBConnectionNext; }
    void IAKBConnection<TOut>.SetNext(IAKBConnection<TOut> connection) { this._AKBConnectionNext = connection; }

    private bool _AKBConnectionIsDisconnected;
    bool IAKBConnection<TOut>.GetIsDisconnected() { return this._AKBConnectionIsDisconnected; }
    void IAKBConnection<TOut>.SetIsDisconnected() { this._AKBConnectionIsDisconnected = true; }
}
