namespace Brimborium.Akloisbissle.Blocks;

public class AKBValue<T>
    : AKBBaseResultSink<T>
    , IAKBResultSink<T>
    , IAKBParameterSource<T>
    , IAKBResultSinkNext<T> {
    private readonly Func<T, AKBExecutionContext, CancellationToken, Task>? _OnChanged;
    private readonly Func<T, AKBExecutionContext, CancellationToken, Task>? _OnValue;
    private readonly Func<Exception, AKBExecutionContext, CancellationToken, Task>? _OnError;
    private readonly Func<bool, AKBExecutionContext, CancellationToken, Task>? _OnDone;
    private T _Value = default!;
    private bool _HasValue = false;

    public AKBValue(
        string name,
        Func<T, AKBExecutionContext, CancellationToken, Task>? onChanged = default,
        Func<T, AKBExecutionContext, CancellationToken, Task>? onValue = default,
        Func<Exception, AKBExecutionContext, CancellationToken, Task>? onError = default,
        Func<bool, AKBExecutionContext, CancellationToken, Task>? onDone = default
        ) : base(name) {
        this._OnChanged = onChanged;
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
    }

    /// <summary>
    /// Set Value without propagation.
    /// </summary>
    /// <param name="value"></param>
    public void SetValue(T value) {
        this._Value = value;
        this._HasValue = true;
    }

    /// <inheritdoc />
    public Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    IDisposable IAKBResultSink<T>.ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();


    /// <inheritdoc />
    public async Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnChanged is { } onChanged) {
            await onChanged(value, executionContext, cancellation).ConfigureAwait(false);
        }
        if (this._OnValue is { } onValue) {
            await onValue(value, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnError is { } onError) {
            await onError(error, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.WriteError(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnDone is { } onDone) {
            await onDone(force, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    private AKBConnection<T>? _Connection;

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);
}
