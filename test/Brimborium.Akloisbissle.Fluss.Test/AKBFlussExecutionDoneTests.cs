using System.Diagnostics;

namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussExecutionControllingTests {

    [Test]
    public async Task SetDoneNoExecution() {
        AKBFlussExecutionControlling done = new();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        using (var locked = done.EnterLockScope(out var processMode)) {
            await Assert.That(processMode).IsEqualTo(AKBFlussProcessMode.Running);
            await Assert.That(done.ExecutionCount).IsEqualTo(1);
        }

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        using (var locked = done.EnterLockScope(out var processMode)) {
            await Assert.That(processMode).IsEqualTo(AKBFlussProcessMode.Running);
            await Assert.That(done.ExecutionCount).IsEqualTo(1);
        }

        Task taskDone;
        using (var locked = done.EnterLockScope(out var isDone)) {
            taskDone = locked.EnableCompleting();
            if (locked.NeedsProcessDone()) {
                locked.SetProcessDoneTask(() => Task.CompletedTask);
            }
        }
        await taskDone;

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await taskDone;
    }

    [Test]
    public async Task SetDoneWithExecution() {
        AKBFlussExecutionControlling done = new();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        Task taskDone;
        using (var locked = done.EnterLockScope(out var processMode)) {
            await Assert.That(done.ExecutionCount).IsEqualTo(1);
            processMode.ThowIfNotRunning();
            taskDone = locked.EnableCompleting();

            await Assert.That(taskDone.IsCompleted).IsFalse();
        }
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await taskDone;

        using (var locked = done.EnterLockScope(out var processMode)) {
            await Assert.That(processMode.IsCompletedOrFinished()).IsTrue();
            await Assert.That(done.ExecutionCount).IsEqualTo(0);
        }

        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        await taskDone;
    }

    [Test]
    public async Task InitialState() {
        AKBFlussExecutionControlling done = new();

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(done.ProcessMode).IsEqualTo(AKBFlussProcessMode.Running);
    }

    [Test]
    public async Task MultipleScopesCountUntilAllDisposed() {
        AKBFlussExecutionControlling done = new();

        var first = done.EnterLockScope(out var firstIsDone);
        var second = done.EnterLockScope(out var secondIsDone);

        await Assert.That(done.ProcessMode.IsCompletedOrFinished()).IsFalse();
        await Assert.That(done.ExecutionCount).IsEqualTo(2);

        var taskDone = first.EnableCompleting();
        await Assert.That(done.ProcessMode.IsRunningOrCompleting()).IsTrue();
        await Assert.That(taskDone.IsCompleted).IsFalse();

        first.Dispose();
        await Assert.That(done.ExecutionCount).IsEqualTo(1);
        await Assert.That(taskDone.IsCompleted).IsFalse();

        second.Dispose();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(taskDone.IsCompleted).IsTrue();
        await Assert.That(done.ProcessMode.IsCompletedOrFinished()).IsTrue();

        await taskDone;
    }

    [Test]
    public async Task EnableCompletingReturnsSameTask() {
        AKBFlussExecutionControlling done = new();
        var scope = done.EnterLockScope(out var isDone);

        await Assert.That(isDone).IsEqualTo(AKBFlussProcessMode.Running);

        var first = scope.EnableCompleting();
        var second = scope.EnableCompleting();

        await Assert.That(first).IsSameReferenceAs(second);

        scope.Dispose();

        await first;
    }

    [Test]
    public async Task SetCompletedNoExecutionFaultsTask() {
        AKBFlussExecutionControlling sut = new();
        Task taskDone;
        using (var lockScope = sut.EnterLockScope(out var firstIsDone)) {
            sut.SetCompletedForced();
            taskDone = lockScope.EnableCompleting();
        }
        await Assert.That(taskDone.IsFaulted).IsTrue();
        await Assert.That(sut.ProcessMode).IsEqualTo(AKBFlussProcessMode.Completed);

        await Assert.ThrowsAsync(typeof(AKBAlreadyDoneException),
            async () => {
                await taskDone;
            });
        using (var scope = sut.EnterLockScope(out var processMode)) {
            await Assert.That(processMode.IsCompletedOrFinished()).IsTrue();
        }
    }

    [Test]
    public async Task SetCompletedWithActiveScopesFaultsCompletionTask() {
        AKBFlussExecutionControlling sut = new();
        Task taskDone;
        using (var scope = sut.EnterLockScope(out var processMode)) {
            await Assert.That(processMode.IsCompletedOrFinished()).IsFalse();
            sut.SetCompletedForced();

            using (var scope2 = sut.EnterLockScope(out _)) {
                taskDone = scope2.EnableCompleting();
                await Assert.That(sut.ExecutionCount).IsEqualTo(2);
            }
            await Assert.That(sut.ExecutionCount).IsEqualTo(1);
        }
        await Assert.That(sut.ExecutionCount).IsEqualTo(0);
        await Assert.That(taskDone.IsCompleted).IsTrue();
        await Assert.That(taskDone.IsFaulted).IsTrue();

        await Assert.ThrowsExactlyAsync<AKBAlreadyDoneException>(
            async () => {
                await taskDone;
            });
    }

    [Test]
    public async Task ConcurrentEnableCompletingReturnsSameTaskAndCompletesAfterLastScope() {
        AKBFlussExecutionControlling done = new();
        var scopes = Enumerable.Range(0, 20)
            .Select(index => done.EnterLockScope(out _))
            .ToArray();
        var completionTasks = new Task[20];
        Parallel.For(0, completionTasks.Length, i => {
            var scope = scopes[i];
            completionTasks[i] = scope.EnableCompleting();
        });

        await Assert.That(done.ExecutionCount).IsEqualTo(20);

        foreach (var taskDone in completionTasks) {
            await Assert.That(taskDone).IsSameReferenceAs(completionTasks[0]);
            await Assert.That(taskDone.IsCompleted).IsFalse();
        }

        foreach (var scope in scopes) {
            scope.Dispose();
        }

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(completionTasks[0].IsCompleted).IsTrue();
        await completionTasks[0];
    }

    [Test]
    public async Task TestEnterLockScope1000() {
        const int Count = 1000;

        AKBFlussExecutionControlling done = new();

        List<AKBFlussExecutionControlling.AKBFlussExecutionDoneDisposable> scopes = new(Count);
        for (int i = 0; i < Count; i++) {
            var d = done.EnterLockScope(out var isDone);
            scopes.Add(d);
        }

        Task? taskFirst = default;
        for (int i = Count - 1; 0 <= i; i--) {
            var scope = scopes[i];
            var task = scope.EnableCompleting();
            if (taskFirst is null) { taskFirst = task; }
            scope.Dispose();
            await Assert.That(done.ExecutionCount).IsEqualTo(i);
            await Assert.That(taskFirst).IsSameReferenceAs(task);
        }
        if (taskFirst is { }) {
            await taskFirst;
        }
    }
}
