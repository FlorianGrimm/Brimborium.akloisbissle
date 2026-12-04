namespace Brimborium.Akloisbissle;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public sealed class AKBParameterSource<T>
    : IAKBParameterSource<T> {
    private readonly Func<T, IAKBExecutionContext, CancellationToken, Task> _OnValue;
    private readonly Func<Exception, IAKBExecutionContext, CancellationToken, Task> _OnError;
    private readonly Func<bool, IAKBExecutionContext, CancellationToken, Task> _OnDone;
    private readonly string _Name;
    private bool _IsDone;

    public AKBParameterSource(
        Func<T, IAKBExecutionContext, CancellationToken, Task> onValue,
        Func<Exception, IAKBExecutionContext, CancellationToken, Task> onError,
        Func<bool, IAKBExecutionContext, CancellationToken, Task> onDone,
        string name) {
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
        this._Name = name;
    }

    string IAKBConnectionPoint.GetName() => this._Name;

    public bool GetIsDone() => this._IsDone;

    private AKBConnection<T>? _Connection;
    void IAKBParameterSource<T>.OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);

    void IAKBParameterSource<T>.OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);
    bool IAKBParameterSource<T>.GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    async Task IAKBParameterSourceProcess<T>.ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            throw new AKBAlreadyDoneException();
        }
        try {
            await executionContext.LogProcessValue(value, this).ConfigureAwait(false);
            await this._OnValue(value, executionContext, cancellation);
        } catch (Exception error) {
            await executionContext.LogProcessError(error, this).ConfigureAwait(false);
            await this._OnError(error, executionContext, cancellation);
        }
    }

    async Task IAKBParameterSourceProcess<T>.ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            throw new AKBAlreadyDoneException();
        }
        await executionContext.LogProcessError(error, this).ConfigureAwait(false);
        await this._OnError(error, executionContext, cancellation);
    }

    async Task IAKBParameterSourceProcess<T>.ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) { return; }
        this._IsDone = true;
        await executionContext.LogProcessDone(force, this).ConfigureAwait(false);
        await this._OnDone(force, executionContext, cancellation);
    }

    private string GetDebuggerDisplay() => this._Name;
}
