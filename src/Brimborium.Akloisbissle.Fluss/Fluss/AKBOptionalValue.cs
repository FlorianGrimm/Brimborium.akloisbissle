namespace Brimborium.Akloisbissle.Fluss;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public sealed class AKBOptionalValue<T> {
    private int _ValueState;
    private T _Value;

    public AKBOptionalValue() {
        this._ValueState = 0;
        this._Value = default(T)!;
    }

    public bool SetValueIfNotSet(T value) {
        if (this._ValueState is -1 or 2) {
            throw new AKBAlreadyDoneException();
        } else if (this._ValueState == 0) {
            this._ValueState = 1;
            this._Value = value;
            return true;
        } else if (this._ValueState == 1) {
            return false;
        } else {
            throw new InvalidOperationException("Invalid value state");
        }
    }

    public void SetValue(T value) {
        if (this._ValueState is -1 or 2) {
            throw new AKBAlreadyDoneException();
        } else if (this._ValueState is 0 or 1) {
            this._ValueState = 1;
            this._Value = value;
            return;
        } else {
            throw new InvalidOperationException("Invalid value state");
        }
    }

    public void SetDone() {
        if (0 == this._ValueState) {
            this._ValueState = -1;
            this._Value = default(T)!;
            if (this._TCSDone is { } tcs) {
                tcs.SetException(new AKBAlreadyDoneException());
            }
        } else if (1 == this._ValueState) {
            this._ValueState = 2;
            if (this._TCSDone is { } tcs) {
                tcs.SetResult(this);
            }
        }
    }

    public bool TryGetValue(out T value) {
        if (this._ValueState is 1 or 2) {
            value = this._Value;
            return true;
        } else {
            value = default(T)!;
            return false;
        }
    }

    private TaskCompletionSource<AKBOptionalValue<T>>? _TCSDone;

    public Task<AKBOptionalValue<T>> GetTaskDone() {
        if (this.GetIsDone()) {
            if (this._TCSDone is { } tcs) {
                return tcs.Task;
            } else {
                return Task.FromResult<AKBOptionalValue<T>>(this);
            }
        } else {
            var tcs = new TaskCompletionSource<AKBOptionalValue<T>>();
            this._TCSDone = tcs;
            return tcs.Task;
        }
    }

    public bool HasValue => this._ValueState is 1 or 2;
    public bool GetIsDone() => this._ValueState is -1 or 2;

    private string GetDebuggerDisplay() {
        return (this._ValueState) switch {
            -1 => "NoValue,Done",
            0 => "NoValue,NotDone",
            1 => "HasValue,NotDone",
            2 => "HasValue,Done",
            _ => "Invalid ValueState"
        };
    }
}