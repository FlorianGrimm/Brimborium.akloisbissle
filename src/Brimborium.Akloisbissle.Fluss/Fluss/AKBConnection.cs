namespace Brimborium.Akloisbissle.Fluss;

public interface IAKBConnection<TOut>
    : IAKBFlussBlockProcess<TOut>
    , IDisposable {
    void SetNext(IAKBConnection<TOut> connection);
    IAKBConnection<TOut>? GetNext();
    void SetIsDisconnected();
    bool GetIsDisconnected();
}

public sealed class AKBConnection<TOut>
    : IAKBConnection<TOut> {
    public readonly AKBFlussBlockConnecting<TOut> Source;
    public readonly IAKBFlussBlockProcess<TOut> NextBlock;

    private bool _IsDisposed;
    private bool _IsDone;

    public AKBConnection(
        AKBFlussBlockConnecting<TOut> source,
        IAKBFlussBlockProcess<TOut> nextBlock) {
        this.Source = source;
        this.NextBlock = nextBlock;
    }
    public void Dispose() {
        if (this._IsDisposed) {
            return;
        } else {
            this._IsDone = this._IsDisposed = true;

            this.Source.Disconnect(this.NextBlock);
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
