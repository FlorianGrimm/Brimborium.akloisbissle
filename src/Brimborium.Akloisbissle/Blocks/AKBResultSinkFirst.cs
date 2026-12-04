namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Receives and retains the first value processed.
/// </summary>
/// <typeparam name="T">The type of value received by the sink.</typeparam>
public sealed class AKBResultSinkFirst<T>
    : AKBResultSinkBase<T> {
    private readonly T _FallbackValue;
    private readonly bool _HasFallbackValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkFirst(string name) : base(default, name) {
        this._FallbackValue = default!;
        this._HasFallbackValue = false;
    }

    /// <summary>
    /// Initializes a result sink with a fallback value.
    /// </summary>
    /// <param name="fallbackValue">The value to use as the fallback.</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkFirst(T fallbackValue, string name) : base(default, name) {
        this._FallbackValue = fallbackValue;
        this._HasFallbackValue = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkFirst"/> class.
    /// </summary>
    /// <param name="name">The name associated with the result sink.</param>
    public AKBResultSinkFirst(Func<T, Task>? onChanged, string name) : base(onChanged, name) {
        this._FallbackValue = default!;
        this._HasFallbackValue = false;
    }

    /// <summary>
    /// Initializes a result sink with a fallback value.
    /// </summary>
    /// <param name="fallbackValue">The value to use as the fallback.</param>
    /// <param name="name">The name of the result sink.</param>
    public AKBResultSinkFirst(Func<T, Task>? onChanged, T fallbackValue, string name) : base(onChanged, name) {
        this._FallbackValue = fallbackValue;
        this._HasFallbackValue = true;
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
        } else if (this._HasFallbackValue) {
            value = this._FallbackValue;
            return true;
        } else {
            value = default;
            return false;
        }
    }

    /// <inheritdoc/>
    public override async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // ok
        } else if (this._HasValue) {
            // already has value, ignore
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
