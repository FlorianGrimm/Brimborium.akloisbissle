namespace Brimborium.Akloisbissle;

/// <summary>
/// Provides a base implementation for a result sink that processes values and tracks errors and completion.
/// </summary>
/// <remarks>Derived types implement value processing. Errors are collected and completion is tracked by the sink.</remarks>
/// <typeparam name="T">The type of values processed by the result sink.</typeparam>
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public abstract class AKBResultSinkBase<T> : IAKBConnectionPoint, IAKBParameterSource<T> {
    protected bool _IsDone;
    private readonly string _Name;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkBase{T}"/> class with the specified name.
    /// </summary>
    /// <param name="name">The name of the result sink.</param>
    protected AKBResultSinkBase(string name) {
        this._Name = name;
    }

    private AKBConnection<T>? _Connection;

    /// <inheritdoc/>
    public void OnConnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnConnected(ref this._Connection, connection);

    /// <inheritdoc/>
    public void OnDisconnected(AKBConnection<T> connection) => AKBConnection<T>.HandleOnDisconnected(ref this._Connection, connection);

    /// <inheritdoc />
    public bool GetParameterSourceIsConnected() => AKBConnection<T>.GetIsConnected(ref this._Connection);

    /// <inheritdoc/>
    public bool GetIsDone() => this._IsDone;

    /// <inheritdoc/>
    public abstract Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation);

    private List<Exception>? _ListError;

    /// <inheritdoc/>
    public async Task ProcessError(Exception error, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        (this._ListError ??= new()).Add(error);

        await executionContext.LogProcessError(error, this).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ProcessDone(bool force, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            return;
        } else {
            this._IsDone = true;

            await executionContext.LogProcessDone(force, this).ConfigureAwait(false);
        }
    }

    /* public abstract bool TryGetValue([MaybeNullWhen(false)] out T value); */

    /// <summary>
    /// Gets the errors, if any.
    /// </summary>
    /// <param name="value">When this method returns, contains the list of errors if one is available; otherwise, the default value.</param>
    /// <returns>true if a list of errors is available; otherwise, false.</returns>
    public bool TryGetError([MaybeNullWhen(false)] out List<Exception> value) {
        if (this._ListError is { } listError) {
            value = listError;
            return true;
        } else {
            value = default;
            return false;
        }
    }

    /// <inheritdoc/>
    public string GetName() => this._Name;

    private string GetDebuggerDisplay() => this._Name;

}

/// <summary>
/// Receives and retains the first value processed.
/// </summary>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkFirst<T> : AKBResultSinkBase<T> {
    private T _Value = default!;
    private bool _HasValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkFirst(string name) : base(name) { }

    /// <inheritdoc/>
    public override async Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            // ok
        } else if (this._HasValue) {
            // already has value, ignore
        } else {
            this._Value = value;
            this._HasValue = true;

            await executionContext.LogProcessValue<T>(value, this).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Gets the value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns `true`, contains the value; otherwise, contains the default value.</param>
    /// <returns>`true` if a value is available; otherwise, `false`.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T value) {
        if (this._HasValue) {
            value = this._Value;
            return true;
        } else {
            value = default;
            return false;
        }
    }
}

/// <summary>
/// A result sink that retains the most recently received value.
/// </summary>
/// <remarks>Use <see cref="TryGetValue"/> to retrieve the retained value. It returns <see langword="false"/>
/// until a value has been received.</remarks>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkLast<T> : AKBResultSinkBase<T> {
    private readonly Func<T, Task>? _OnChanged;
    private T _Value = default!;
    private bool _HasValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(string name) : base(name) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="onChanged">callback</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(Func<T, Task> onChanged, string name) : base(name) {
        this._OnChanged = onChanged;
    }

    /// <inheritdoc/>
    public override async Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            //
        } else {
            this._Value = value;
            this._HasValue = true;
            await executionContext.LogProcessValue<T>(value, this).ConfigureAwait(false);
            if (this._OnChanged is { } onChanged) {
                await onChanged(value).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Gets the stored value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns true, the stored value; otherwise, the default value for T.</param>
    /// <returns>true if a value is available; otherwise, false.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T value) {
        if (this._HasValue) {
            value = this._Value;
            return true;
        } else {
            value = default;
            return false;
        }
    }
}

/// <summary>
/// Collects processed values in a list.
/// </summary>
/// <typeparam name="T">The type of values collected.</typeparam>
public sealed class AKBResultSinkList<T> : AKBResultSinkBase<T> {
    private readonly List<T> _Values = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkList"/> class.
    /// </summary>
    /// <param name="name">The name of the result sink list.</param>
    public AKBResultSinkList(string name) : base(name) { }

    /// <inheritdoc/>
    public override Task ProcessValue(T value, IAKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._IsDone) {
            //
        } else {
            this._Values.Add(value);
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets the list when it contains at least one item.
    /// </summary>
    /// <param name="value">The list if it contains at least one item; otherwise, the default value.</param>
    /// <returns>true if the list contains at least one item; otherwise, false.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out List<T> value) {
        if (this._Values.Count > 0) {
            value = this._Values;
            return true;
        } else {
            value = default;
            return false;
        }
    }
}