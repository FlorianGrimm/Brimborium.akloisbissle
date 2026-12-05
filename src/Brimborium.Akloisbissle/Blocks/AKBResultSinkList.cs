namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Collects processed values in a list.
/// </summary>
/// <typeparam name="T">The type of values collected.</typeparam>
public sealed class AKBResultSinkList<T>
    : AKBResultSinkBase<T> {
    private readonly List<T> _Values = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="AKBResultSinkList"/> class.
    /// </summary>
    /// <param name="name">The name of the result sink list.</param>
    public AKBResultSinkList(string name) : base(default, name) { }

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

    /// <inheritdoc/>
    public override async Task NextValue(T value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this.IsDone) {
            // ok
        } else {
            this._Values.Add(value);
            await this.WriteValue(value, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    public override Task NextDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._TCSDone is { } tcs) {
            tcs.SetResult(this._Values);
        }
        return base.NextDone(force, executionContext, cancellation);
    }

    private TaskCompletionSource<List<T>>? _TCSDone;

    public Task<List<T>> GetTaskDone() {
        if (this.IsDone) {
            if (this._TCSDone is { } tcs) {
                return tcs.Task;
            } else {
                return Task.FromResult(this._Values);
            }
        } else {
            TaskCompletionSource<List<T>> tcs = new();
            this._TCSDone = tcs;
            return tcs.Task;
        }
    }

}
