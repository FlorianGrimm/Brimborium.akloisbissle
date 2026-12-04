namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides a base implementation for a result sink that processes values and tracks errors and completion.
/// </summary>
/// <remarks>Derived types implement value processing. Errors are collected and completion is tracked by the sink.</remarks>
/// <typeparam name="T">The type of values processed by the result sink.</typeparam>
public abstract class AKBResultSinkBase<T>
    : AKBBaseResultSink<T>
    , IAKBParameterSource<T>
    , IAKBResultSink<T>
    , IAKBResultSinkNext<T> {
    protected AKBConnection<T>? _Connection;
    protected readonly Func<T, Task>? _OnChanged;

    protected T _Value = default!;
    protected bool _HasValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkBase(Func<T, Task>? onChanged, string name) : base(name) {
        this._OnChanged = onChanged;
    }

    /// <inheritdoc />
    public bool GetIsDone() => this.IsDone;

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);

    /// <inheritdoc />
    void IAKBParameterSource<T>.OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc />
    IDisposable IAKBResultSink<T>.ConnectTo(IAKBParameterSource<T> nextParameterSource)
        => this.HandleConnectTo(new AKBConnection<T>(this, nextParameterSource));

    /// <inheritdoc />
    public bool GetResultSinkIsConnected() => this.HandleGetIsConnected();

    /// <inheritdoc/>
    public virtual async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public virtual Task NextError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        this.AddException(error);
        return this.WriteError(error, executionContext, cancellation);
    }

    /// <inheritdoc />
    public virtual Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.WriteDone(force, executionContext, cancellation);

    /// <inheritdoc />
    public Task ProcessValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextValue(value, executionContext, cancellation);

    /// <inheritdoc />
    public Task ProcessError(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextError(error, executionContext, cancellation);

    /// <inheritdoc />
    public Task ProcessDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this.NextDone(force, executionContext, cancellation);

    private List<Exception>? _ListException;

    protected void AddException(Exception error) {
        (this._ListException = new List<Exception>()).Add(error);
    }

    public bool TryGetError([MaybeNullWhen(false)] out List<Exception> value) {
        if (this._ListException is {Count:>0 } listException) {
            value = listException;
            return true;
        } else {
            value = default;
            return false;
        }
    }
}
