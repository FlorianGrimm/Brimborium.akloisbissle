namespace Brimborium.Akloisbissle;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public sealed class AKBSourceDelegate<T> : IAKBParameterSource<T> {
    private bool _IsDone;
    private readonly Func<T, IAKBExecutionContext, CancellationToken, Task> _OnValue;
    private readonly Func<Exception, IAKBExecutionContext, CancellationToken, Task> _OnError;
    private readonly Func<bool, IAKBExecutionContext, CancellationToken, Task> _OnDone;
    private readonly string _Name;

    public AKBSourceDelegate(
        Func<T, IAKBExecutionContext, CancellationToken, Task> onValue,
        Func<Exception, IAKBExecutionContext, CancellationToken, Task> onError,
        Func<bool, IAKBExecutionContext, CancellationToken, Task> onDone,
        string name
        ) {
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
        this._Name = name;
    }

    public string GetName() => this._Name;

    private AKBConnection<T>? _Connection;

    public void OnConnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);
    }

    public void OnDisconnected(AKBConnection<T> connection) {
        AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);
    }

    public bool GetIsDone() => this._IsDone;

    public async Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            throw new AKBAlreadyDoneException();
        } else {
            try {
                await this._OnValue(value, executionContext, cancellation).ConfigureAwait(false);
            } catch (System.Exception error){
                await this._OnError(error, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }

    public Task ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        return this._OnError(error, executionContext, cancellation);
    }

    public Task ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            // already done
            return Task.CompletedTask;
        } else {
            this._IsDone = true;
            return this._OnDone(force, executionContext, cancellation);
        }
    }

    private string GetDebuggerDisplay() => this._Name;
}

