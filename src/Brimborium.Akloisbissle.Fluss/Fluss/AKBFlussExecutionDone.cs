using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Tracks active execution scopes and signals when execution has completed.
/// </summary>
/// <remarks>Synchronizes execution entry, completion state, and completion notifications across concurrent
/// callers.</remarks>
public sealed class AKBFlussExecutionControlling : IDisposable {
    /// <summary>
    /// Gets the lock used to synchronize access.
    /// </summary>
    public readonly System.Threading.Lock Lock;
    private AKBFlussProcessMode _ProcessMode;
    private nint _ExecutionCount;
    private readonly System.Threading.Tasks.TaskCompletionSource _DoneTCS;
    private Func<System.Threading.Tasks.Task>? _FnProcessDoneTask;
    private System.Threading.Tasks.Task? _ProcessDoneTask;
    private System.Threading.Tasks.Task? _WaitforDoneTask;
    private AKBDisposables? _Disposables;

    public AKBFlussProcessMode ProcessMode => this._ProcessMode;

    public AKBDisposables Disposables {
        get {
            {
                if (this._Disposables is { } result) {
                    return result;
                }
            } 

            
            {
                using (this.Lock.EnterScope()) {
                    if (this._Disposables is { } result) {
                        return result;
                    } else {
                        return this._Disposables = new();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Gets the number of currently active execution scopes.
    /// </summary>
    public nint ExecutionCount => _ExecutionCount;

    /// <summary>
    /// Initializes a new execution-state tracker with no active executions.
    /// </summary>
    public AKBFlussExecutionControlling() {
        this.Lock = new();
        this._DoneTCS = new();
    }

    private async Task WaitforDoneAsync() {
        try {
            try {
                // wait for the trigger
                await this._DoneTCS.Task.ConfigureAwait(false);
            } finally {
                if (this._FnProcessDoneTask is { } fn
                    && this._ProcessDoneTask is null) {
                    this._ProcessDoneTask = fn();
                }
                if (this._ProcessDoneTask is { } processDoneTask) {
                    await processDoneTask.ConfigureAwait(false);
                } else {
                    this._ProcessDoneTask = Task.CompletedTask;
                }
            }
        } finally {
            using (this.Lock.EnterScope()) {
                this._ProcessMode = AKBFlussProcessMode.Completed;
            }
        }
    }

    /// <summary>
    /// Enters an active execution scope.
    /// </summary>
    /// <param name="isDone">
    /// <see langword="true"/> when execution is no longer accepting new scopes; otherwise, <see langword="false"/>.
    /// </param>
    /// <returns>A disposable scope that decrements the active execution count when disposed.</returns>
    /// <remarks>
    /// Dispose the returned scope exactly once after the execution is finished.
    /// </remarks>
    /// <example>
    /// <code>
    ///    using (this.LockDone.EnterLockScope(out var processMode)) {
    ///        processMode.ThowIfNotRunning();
    ///        ...
    ///    }
    /// </code>
    /// </example>
    public AKBFlussExecutionDoneDisposable EnterLockScope(out AKBFlussProcessMode processMode) {
        using (this.Lock.EnterScope()) {
            processMode = this._ProcessMode;
            if (processMode is AKBFlussProcessMode.Completing
                or AKBFlussProcessMode.Completed
                or AKBFlussProcessMode.Finished) {
                return new AKBFlussExecutionDoneDisposable(this, false);
            }

            {
                nint executionCount = this._ExecutionCount;
                System.Threading.Interlocked.Exchange(ref this._ExecutionCount, executionCount + 1);
                return new AKBFlussExecutionDoneDisposable(this, true);
            }
        }
    }

    /// <summary>
    /// Completes the execution or enables completion tracking for pending executions.
    /// </summary>
    /// <remarks>Returns the existing completion task when completion has already been enabled.</remarks>
    /// <returns>A task that completes when execution finishes.</returns>
    internal Task EnableCompleting() {
        {
            if (this._ProcessMode 
                    is AKBFlussProcessMode.Completing
                    or AKBFlussProcessMode.Completed
                    or AKBFlussProcessMode.Finished
                    ) {
                return this._WaitforDoneTask ??= Task.CompletedTask;
            }
        }

        {
            Task result;
            using (this.Lock.EnterScope()) {
                if (this._WaitforDoneTask is { } waitforDoneTask) {
                    result = waitforDoneTask;
                } else {
                    result = this._WaitforDoneTask = this.WaitforDoneAsync();
                }
                if (this._ProcessMode == AKBFlussProcessMode.Running) {
                    this._ProcessMode = AKBFlussProcessMode.Completing;
                    if (this._ExecutionCount <= 0) {
                        this._DoneTCS.TrySetResult();
                    }
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Forces completion and faults the completion task with <see cref="AKBAlreadyDoneException"/>.
    /// </summary>
    /// <remarks>
    /// This operation prevents future execution scopes from being entered. Repeated calls retain the existing task.
    /// </remarks>
    public void SetCompletedForced() {
        using (this.Lock.EnterScope()) {
            if (this._DoneTCS.Task.IsCompleted) {
                //done
            } else {
                this._DoneTCS.TrySetException(new AKBAlreadyDoneException());
            }
        }
    }

    /// <summary>
    /// Removes an active execution scope and completes enabled completion tracking when no scopes remain.
    /// </summary>
    /// <remarks>
    /// This method is called by <see cref="AKBFlussExecutionDoneDisposable.Dispose"/>.
    /// </remarks>
    internal void LeaveScope() {
        using (this.Lock.EnterScope()) {
            nint executionCount = this._ExecutionCount - 1;
            System.Threading.Interlocked.Exchange(ref this._ExecutionCount, executionCount);
            if (executionCount <= 0) {
                if (this._ProcessMode == AKBFlussProcessMode.Completing) {
                    this._DoneTCS.TrySetResult();
                }
            }
        }
    }

    internal bool NeedsProcessDone() => this._FnProcessDoneTask is null && this._ProcessDoneTask is null;

    internal void SetProcessDoneTask(Func<Task> fnProcessDoneAsync) {
        using (this.Lock.EnterScope()) {
            if (this._FnProcessDoneTask is null && this._ProcessDoneTask is null) { 
                this._FnProcessDoneTask = fnProcessDoneAsync;
            }
        }
    }


    internal Task SetProcessDoneTask(Task processDoneTask) {
        if (processDoneTask.IsCompleted) {
            return processDoneTask;
        } else {
            this._ProcessDoneTask = processDoneTask;
            return this.EnableCompleting();
        }
    }

    /// <summary>
    /// Marks the execution as finished.
    /// </summary>
    /// <returns>true if the execution was changed to finished; otherwise, false.</returns>
    /// <example>
    /// <code>
    ///     public async Task ProcessFinishAsync(CancellationToken cancellation) {
    ///         if (this.LockDone.SetFinished()) {
    ///             using (this.LockDone) { 
    ///                 await this.HandleProcessFinishAsync(cancellation);
    ///             }
    ///         }
    ///     }
    /// </code>
    /// </example>
    public bool SetFinished() {
        using (this.Lock.EnterScope()) {
            if (this._ProcessMode == AKBFlussProcessMode.Finished) {
                return false;
            } else {
                this._ProcessMode = AKBFlussProcessMode.Finished;
                if (this._WaitforDoneTask is null or { IsCompletedSuccessfully: true }) {
                    this._WaitforDoneTask = Task.CompletedTask;
                }
                return true;
            }
        }
    }

    public void Dispose() {
        this._ProcessMode = AKBFlussProcessMode.Finished;
        using (var disposables = this._Disposables ) {
            this._Disposables = null;
        }
    }


    /// <summary>
    /// Represents an active execution scope tracked by <see cref="AKBFlussExecutionControlling"/>.
    /// </summary>
    public struct AKBFlussExecutionDoneDisposable : IDisposable {
        private AKBFlussExecutionControlling _Done;

        private bool _EnableDispose;

        internal AKBFlussExecutionDoneDisposable(AKBFlussExecutionControlling done, bool enableDispose) {
            this._Done = done;
            this._EnableDispose = enableDispose;
        }

        /// <summary>
        /// Completes the execution or enables completion tracking for pending executions.
        /// </summary>
        /// <remarks>Returns the existing completion task when completion has already been enabled.</remarks>
        /// <returns>A task that completes when execution finishes.</returns>
        /// <example>
        /// <code>
        /// using (var lockScope = this.LockDone.EnterLockScope(out var processMode)) {
        ///     completingTask = lockScope.EnableCompleting();
        ///     var processDoneTask = this._Next.ProcessDoneAsync(executionContext, cancellation);
        ///     await lockScope.SetProcessDoneTask(processDoneTask).ConfigureAwait(false);
        /// }
        /// await completingTask.ConfigureAwait(false);
        /// await this.ProcessFinishAsync(cancellation).ConfigureAwait(false);
        /// </code>
        /// </example>
        public Task EnableCompleting() => this._Done.EnableCompleting();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool NeedsProcessDone() => this._Done.NeedsProcessDone();

        /// <summary>
        /// Sets the task that represents process completion.
        /// </summary>
        /// <param name="fnProcessDoneAsync">The task that represents process completion.</param>
        public void SetProcessDoneTask(Func<Task> fnProcessDoneAsync) => this._Done.SetProcessDoneTask(fnProcessDoneAsync);

        /// <summary>
        /// Marks the execution as finished.
        /// </summary>
        /// <returns>true if the execution was changed to finished; otherwise, false.</returns>
        public bool SetFinished() => this._Done.SetFinished();

        /// <summary>
        /// Leaves the current execution scope.
        /// </summary>
        /// <remarks>
        /// Dispose this scope exactly once when the associated execution finishes.
        /// </remarks>
        public void Dispose() {
            if (this._EnableDispose) {
                this._EnableDispose = false;
                this._Done.LeaveScope();
            }
        }

    }
}