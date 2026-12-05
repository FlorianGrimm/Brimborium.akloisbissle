namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Receives and retains the first value processed.
/// </summary>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkFirst<T>
    : AKBResultSinkBase<T> {
    private readonly AKBOptionalValue<T> _Value = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkFirst(string name) : base(default, name) {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkFirst(Func<T, Task>? onChanged, string name) : base(onChanged, name) {
    }

    /// <summary>
    /// Gets the value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns `true`, contains the value; otherwise, contains the default value.</param>
    /// <returns>`true` if a value is available; otherwise, `false`.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T value) => this._Value.TryGetValue(out value);


    public Task<AKBOptionalValue<T>> GetTaskDone() => this._Value.GetTaskDone();

    /// <inheritdoc/>
    public override async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // ok
        } else if (this._Value.HasValue) {
            // already has value, ignore
        } else {
            this._Value.SetValue(value);
            if (this._OnChanged is { } onChanged) {
                await onChanged(value).ConfigureAwait(false);
            }
            await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        this._Value.SetDone();
        return base.NextDone(force, executionContext, cancellation);
    }
}
