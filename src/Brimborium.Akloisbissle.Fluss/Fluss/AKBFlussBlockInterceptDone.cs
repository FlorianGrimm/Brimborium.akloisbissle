namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussBlockInterceptDone<TOut>
    : IAKBConnection<TOut>
    , IDisposable {
    private readonly AKBFlussBlockConnecting<TOut> _NextBlockConnecting;
    private readonly string _Name;
    private readonly IAKBLogger? _Logger;

    private bool _IsDone;

    public AKBFlussBlockInterceptDone(
        AKBFlussBlockConnecting<TOut> next,
        string name, IAKBLogger? logger) {
        this._NextBlockConnecting = next;
        this._Name = name;
        this._Logger = logger;
    }

    public void Dispose() {
        this._IsDone = true;
    }

    public bool GetIsDone() => this._IsDone;

    public Task NextValueAsync(TOut value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return this._NextBlockConnecting.NextValueAsync(value, executionContext, cancellation);
    }

    public Task NextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        return this._NextBlockConnecting.NextErrorAsync(error, executionContext, cancellation);
    }

    public Task NextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) { 
            return Task.CompletedTask; 
        } else {
            this._IsDone = true;
            if (force) {
                return this._NextBlockConnecting.NextDoneAsync(force, executionContext, cancellation);
            } else {
                return Task.CompletedTask;
            }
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
