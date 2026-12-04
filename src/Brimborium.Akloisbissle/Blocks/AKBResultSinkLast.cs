namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// A result sink that retains the most recently received value.
/// </summary>
/// <remarks>Use <see cref="TryGetValue"/> to retrieve the retained value. It returns <see langword="false"/>
/// until a value has been received.</remarks>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkLast<T>
    : AKBResultSinkBase<T> {
    private readonly T _FallbackValue;
    private readonly bool _HasFallbackValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(string name) : base(default, name) {
        this._FallbackValue = default!;
        this._HasFallbackValue = false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="fallbackValue">The fallback value to use if no other value is received.</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(T fallbackValue, string name) : base(default, name) {
        this._FallbackValue = fallbackValue;
        this._HasFallbackValue = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="onChanged">callback</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(Func<T, Task> onChanged, string name) : base(onChanged, name) {
        this._FallbackValue = default!;
        this._HasFallbackValue = false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkLast"/> class.
    /// </summary>
    /// <param name="onChanged">callback</param>
    /// <param name="fallbackValue">The fallback value to use if no other value is received.</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkLast(Func<T, Task> onChanged, T fallbackValue, string name) : base(onChanged, name) {
        this._FallbackValue = fallbackValue;
        this._HasFallbackValue = true;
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
        } else if (this._HasFallbackValue) {
            value = this._FallbackValue;
            return true;
        } else {
            value = default;
            return false;
        }
    }

    /// <inheritdoc />
    public override async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            //
        } else {
            this._Value = value;
            this._HasValue = true;
            if (this._OnChanged is { } onChanged) {
                await onChanged(value).ConfigureAwait(false);
            }
            await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }
}
