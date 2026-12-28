namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussResultList<TValue>
    : AKBFlussProcess<TValue, TValue> {
    private readonly List<TValue> _ValueList = new();
    private readonly AKBOptionalValue<List<TValue>> _Value = new();
    private readonly Func<TValue, Task>? _OnChanged;

    public AKBFlussResultList(
        string name,
        AKBBlockLogger blockLogger,
        Func<TValue, Task>? onChanged
        ) : base(name, blockLogger) {
        this._OnChanged = onChanged;
        this._Value.SetValue(this._ValueList);
    }

    /// <summary>
    /// Gets the value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns `true`, contains the value; otherwise, contains the default value.</param>
    /// <returns>`true` if a value is available; otherwise, `false`.</returns>
    public List<TValue> GetValue() {
        if (this.LockDone.ProcessMode.IsCompletedOrFinished()) {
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

    public override async Task HandleProcessValueAsync(TValue value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        lock (this._Value) {
            this._ValueList.Add(value);
        }

        if (this._OnChanged is { } onChanged) {
            await onChanged(value).ConfigureAwait(false);
        }

        await this.Next.ProcessValueAsync(value, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleProcessErrorAsync(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessErrorAsyncAlreadyLocked(error, executionContext, cancellation).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public override async Task HandleProcessDoneAsync(AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this.Next.ProcessDoneAsync(executionContext, cancellation).ConfigureAwait(false);
    }
}

//