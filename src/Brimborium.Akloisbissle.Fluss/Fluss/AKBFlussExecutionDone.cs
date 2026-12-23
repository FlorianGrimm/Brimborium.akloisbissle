namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBFlussExecutionDone {
    internal System.Threading.Lock _Lock;
    internal nint _ExecutionCount;
    internal System.Threading.Tasks.TaskCompletionSource? _DoneTCS;
    internal System.Threading.Tasks.Task? _DoneTask;

    public bool IsCompleting => (this._DoneTask is { });

    public bool IsCompleted => (this._DoneTask is { } doneTask) ? doneTask.IsCompleted : false;

    public nint ExecutionCount => _ExecutionCount;

    public AKBFlussExecutionDone() {
        _Lock = new();
        _ExecutionCount = 0;
        _DoneTCS = null;
        _DoneTask = null;
    }

    public AKBFlussExecutionDoneDisposable EnterLockScope(out bool isDone) {
        using (this._Lock.EnterScope()) {
            if (this._DoneTask is { }) {
                return new AKBFlussExecutionDoneDisposable(null, isDone = true);
            }
            nint executionCount = this._ExecutionCount;
            if (executionCount < 0) {
                return new AKBFlussExecutionDoneDisposable(null, isDone = true);
            }
            System.Threading.Interlocked.Exchange(ref this._ExecutionCount, executionCount + 1);
            return new AKBFlussExecutionDoneDisposable(this, isDone = false);
        }
    }

    public Task EnableCompleting() {
        using (this._Lock.EnterScope()) {
            if (this._DoneTask is { } doneTask) {
                return doneTask;
            }
            if (this._DoneTCS is { } doneTCS) {
                return doneTCS.Task;
            } else {
                if (this._ExecutionCount <= 0) {
                    return this._DoneTask = Task.CompletedTask;
                } else {
                    var result = new TaskCompletionSource();
                    this._DoneTCS = result;
                    return this._DoneTask = result.Task;
                }
            }
        }
    }

    public void SetCompleted() {
        using (this._Lock.EnterScope()) {
            if (this._DoneTCS is { } doneTCS) {
                this._DoneTask = doneTCS.Task;
                doneTCS.TrySetException(new AKBAlreadyDoneException());
            } else {
                var result = new TaskCompletionSource();
                this._DoneTCS = result;
                this._DoneTask = result.Task;
                result.TrySetException(new AKBAlreadyDoneException());
            }
        }
    }

    internal void LeaveScope() {
        using (this._Lock.EnterScope()) {
            nint executionCount = this._ExecutionCount;
            System.Threading.Interlocked.Exchange(ref this._ExecutionCount, executionCount - 1);
            if (executionCount <= 1) {
                if (this._DoneTCS is { }) {
                    this._DoneTCS.TrySetResult();
                    return;
                }
                if (this._DoneTask is null) {
                    System.Threading.Interlocked.Exchange(ref this._DoneTask, Task.CompletedTask);
                }
            }
        }
    }
}

public struct AKBFlussExecutionDoneDisposable : IDisposable {
    private AKBFlussExecutionDone? _Done;
    public readonly bool IsDone;

    public AKBFlussExecutionDoneDisposable(AKBFlussExecutionDone? done, bool isDone) {
        this._Done = done;
        this.IsDone = isDone;
    }

    public void Dispose() {
        if (this._Done is { } done) {
            done.LeaveScope();
        }
    }
}
