namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// A result sink that retains the most recently received value.
/// </summary>
/// <remarks>Use <see cref="TryGetValue"/> to retrieve the retained value. It returns <see langword="false"/>
/// until a value has been received.</remarks>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkLast<T>
    : AKBResultSinkBase<T> {
    private readonly AKBOptionalValue<T> _Value = new();
    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(string name) : base(default, name) {
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="onChanged">callback</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(Func<T, Task> onChanged, string name) : base(onChanged, name) {
    }

    /// <summary>
    /// Gets the stored value, if one is available.
    /// </summary>
    /// <param name="value">When this method returns true, the stored value; otherwise, the default value for T.</param>
    /// <returns>true if a value is available; otherwise, false.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T value)
        => this._Value.TryGetValue(out value);

    public Task<AKBOptionalValue<T>> GetTaskDone() => this._Value.GetTaskDone();

    /// <inheritdoc />
    public override async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            //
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
