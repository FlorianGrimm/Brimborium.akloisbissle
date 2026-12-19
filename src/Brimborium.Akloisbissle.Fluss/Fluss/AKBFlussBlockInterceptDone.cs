namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussBlockInterceptDone<TOut>
    : IAKBConnection<TOut> {
    private readonly AKBFlussBlockConnect<TOut> _NextBlockConnecting;
    private readonly string _Name;
    private readonly AKBBlockLogger? _Logger;

    private bool _IsDone;

    public AKBFlussBlockInterceptDone(
        AKBFlussBlockConnect<TOut> next,
        string name, 
        AKBBlockLogger? blockLogger
        ) {
        this._NextBlockConnecting = next;
        this._Name = name;
        this._Logger = blockLogger;
    }
    public IAKBFlussBlockProcess<TOut> NextBlock => _NextBlockConnecting;
    public ValueTask DisposeAsync() {
        this._IsDone = true;
        return ValueTask.CompletedTask;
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
