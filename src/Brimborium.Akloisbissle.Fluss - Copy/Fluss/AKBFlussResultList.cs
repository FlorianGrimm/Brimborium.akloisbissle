namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussResultList<TValue>
        : AKBFlussPlugBase<TValue, TValue> {
    private readonly List<TValue> _ValueList = new();
    private readonly AKBOptionalValue<List<TValue>> _Value = new();
    private readonly Func<TValue, Task>? _OnChanged;

    public AKBFlussResultList(
        Func<TValue, Task>? onChanged,
        string name,
        AKBBlockLogger blockLogger,
        AKBFlussPlugOptions options
        ) : base(name, blockLogger, options) {
        this._OnChanged = onChanged;
        this._Value.SetValue(this._ValueList);
    }

    /// <summary>
    /// Gets the value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns `true`, contains the value; otherwise, contains the default value.</param>
    /// <returns>`true` if a value is available; otherwise, `false`.</returns>
    public List<TValue> GetValue() {
        if (this._IsDone) {
            return this._ValueList;
        } else {
            lock (this._Value) {
                return new(this._ValueList);
            }
        }
    }

    /// <summary>
    /// Gets a task that completes with the optional value.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation and contains the optional value.</returns>
    public Task<AKBOptionalValue<List<TValue>>> GetTaskDone() => this._Value.GetTaskDone();


    // IAKBProcessReceiver<TValue>

    ///Stores the next value and forwards it to the next value handler.The next value to store and process.The cancellation token that can cancel processing.A task that represents the asynchronous operation.

    public override async Task HandleOnNextValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        lock (this._Value) {
            this._ValueList.Add(value);
        }

        if (this._OnChanged is { } onChanged) {
            await onChanged(value).ConfigureAwait(false);
        }

        await this.NextValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleOnNextErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextErrorAsync(error, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleOnNextDoneAsync(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.NextDoneAsync(force, executionContext, cancellation).ConfigureAwait(false);
    }
}

//