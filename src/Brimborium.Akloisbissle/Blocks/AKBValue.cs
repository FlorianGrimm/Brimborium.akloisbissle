namespace Brimborium.Akloisbissle.Blocks;

public class AKBValue<T>
    : AKBBaseSourceSinkNext<T, T> {
    public readonly AKBOptionalValue<T> Value = new();
    private readonly Func<T, AKBExecutionContext, CancellationToken, Task>? _OnChanged;
    private readonly Func<T, AKBExecutionContext, CancellationToken, Task>? _OnValue;
    private readonly Func<Exception, AKBExecutionContext, CancellationToken, Task>? _OnError;
    private readonly Func<bool, AKBExecutionContext, CancellationToken, Task>? _OnDone;

    public AKBValue(
        string name,
        Func<T, AKBExecutionContext, CancellationToken, Task>? onChanged = default,
        Func<T, AKBExecutionContext, CancellationToken, Task>? onValue = default,
        Func<Exception, AKBExecutionContext, CancellationToken, Task>? onError = default,
        Func<bool, AKBExecutionContext, CancellationToken, Task>? onDone = default,
        AKBBaseOptions? options = default
        ) : base(name, options) {
        this._OnChanged = onChanged;
        this._OnValue = onValue;
        this._OnError = onError;
        this._OnDone = onDone;
    }

    /// <summary>
    /// Set Value without propagation.
    /// </summary>
    /// <param name="value"></param>
    public void SetValue(T value) => this.Value.SetValue(value);

    protected override async Task ProcessValueInner(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnChanged is { } onChanged) {
            await onChanged(value, executionContext, cancellation).ConfigureAwait(false);
        }
        if (this._OnValue is { } onValue) {
            this.Value.SetValue(value);
            await onValue(value, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected override async Task ProcessErrorInner(Exception error, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnError is { } onError) {
            await onError(error, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await base.ProcessErrorInner(error, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    protected override async Task ProcessDoneInner(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._OnDone is { } onDone) {
            this.Value.SetDone();
            await onDone(force, executionContext, cancellation).ConfigureAwait(false);
        } else {
            await this.WriteDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Attempts to retrieve the value.
    /// </summary>
    /// <param name="value">When this method returns, contains the retrieved value if it was available.</param>
    /// <returns><see langword="true"/> if a value is available; otherwise, <see langword="false"/>.</returns>
    public bool TryGetValue(out T value) => this.Value.TryGetValue(out value);

    /// <summary>
    /// Gets a task that represents the completion of the value.
    /// </summary>
    /// <returns>A task that produces the optional value.</returns>
    public Task<AKBOptionalValue<T>> GetTaskDone() => this.Value.GetTaskDone();
}
