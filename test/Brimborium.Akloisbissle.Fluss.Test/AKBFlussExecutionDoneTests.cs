namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussExecutionDoneTests {

    [Test]
    public async Task SetDoneNoExecution() {
        AKBFlussExecutionDone done = new();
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

#if false
    [Test]
    public async Task SetDoneWithExecution() {
        AKBFlussExecutionDone done = new();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        Task taskDone;
        using (var locked = done.EnterLockScope(out var isDone)) {
            await Assert.That(locked.IsDone).IsFalse();
            await Assert.That(done.ExecutionCount).IsEqualTo(1);

            if (locked.IsDone) {
                throw new AKBAlreadyDoneException();
            } else {
                await Task.CompletedTask;
                taskDone = done.EnableCompleting();
            }

            await Assert.That(taskDone.IsCompleted).IsFalse();
        }
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(taskDone.IsCompleted).IsTrue();

        using (var locked = done.EnterLockScope(out var isDone)) {
            await Assert.That(isDone).IsTrue();
            await Assert.That(locked.IsDone).IsTrue();
            await Assert.That(done.ExecutionCount).IsEqualTo(0);
        }

        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        await taskDone;
    }

    [Test]
    public async Task InitialState() {
        AKBFlussExecutionDone done = new();

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(done.IsCompleting).IsFalse();
        await Assert.That(done.IsCompleted).IsFalse();
    }

    [Test]
    public async Task MultipleScopesCountUntilAllDisposed() {
        AKBFlussExecutionDone done = new();

        var first = done.EnterLockScope(out var firstIsDone);
        var second = done.EnterLockScope(out var secondIsDone);

        await Assert.That(firstIsDone).IsFalse();
        await Assert.That(secondIsDone).IsFalse();
        await Assert.That(done.ExecutionCount).IsEqualTo(2);

        var taskDone = done.EnableCompleting();
        await Assert.That(done.IsCompleting).IsTrue();
        await Assert.That(taskDone.IsCompleted).IsFalse();

        first.Dispose();
        await Assert.That(done.ExecutionCount).IsEqualTo(1);
        await Assert.That(taskDone.IsCompleted).IsFalse();

        second.Dispose();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(taskDone.IsCompleted).IsTrue();
        await Assert.That(done.IsCompleted).IsTrue();

        await taskDone;
    }

    [Test]
    public async Task EnableCompletingReturnsSameTask() {
        AKBFlussExecutionDone done = new();
        var scope = done.EnterLockScope(out var isDone);

        await Assert.That(isDone).IsFalse();

        var first = done.EnableCompleting();
        var second = done.EnableCompleting();

        await Assert.That(first).IsSameReferenceAs(second);
        await Assert.That(done.IsCompleting).IsTrue();

        scope.Dispose();

        await Assert.That(first.IsCompleted).IsTrue();
        await first;
    }

    [Test]
    public async Task SetCompletedNoExecutionFaultsTask() {
        AKBFlussExecutionDone done = new();

        done.SetCompletedForced();

        await Assert.That(done.IsCompleting).IsTrue();
        await Assert.That(done.IsCompleted).IsTrue();

        var taskDone = done.EnableCompleting();
        await Assert.That(taskDone.IsFaulted).IsTrue();

        await Assert.ThrowsAsync(typeof(AKBAlreadyDoneException),
            async () => {
                await taskDone;
            });
        using (var scope = done.EnterLockScope(out var isDone)) {
            await Assert.That(isDone).IsTrue();
            await Assert.That(scope.IsDone).IsTrue();
        }
    }

    [Test]
    public async Task SetCompletedWithActiveScopesFaultsCompletionTask() {
        AKBFlussExecutionDone done = new();
        var scope = done.EnterLockScope(out var isDone);

        await Assert.That(isDone).IsFalse();

        done.SetCompletedForced();
        var taskDone = done.EnableCompleting();

        await Assert.That(done.ExecutionCount).IsEqualTo(1);
        await Assert.That(taskDone.IsCompleted).IsTrue();
        await Assert.That(taskDone.IsFaulted).IsTrue();

        scope.Dispose();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        await Assert.ThrowsExactlyAsync<AKBAlreadyDoneException>(
            async () => {
                await taskDone;
            });
    }

    [Test]
    public async Task ConcurrentEnableCompletingReturnsSameTaskAndCompletesAfterLastScope() {
        AKBFlussExecutionDone done = new();
        var scopes = Enumerable.Range(0, 20)
            .Select(_ => done.EnterLockScope(out bool isDone))
            .ToArray();

        var completionTasks = new Task[20];
        Parallel.For(0, completionTasks.Length, i => {
            completionTasks[i] = done.EnableCompleting();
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
        AKBFlussExecutionDone done = new();
        List<AKBFlussExecutionDone.AKBFlussExecutionDoneDisposable> list = new(1000);
        for (int i = 0; i < 1000; i++) {
            var d = done.EnterLockScope(out var isDone);
            list.Add(d);
        }
        var task = done.EnableCompleting();
        for (int i = 1000 - 1; 0 <= i; i--) {
            var d = list[i];
            d.Dispose();
            await Assert.That(done.ExecutionCount).IsEqualTo(i);
        }
        await task;

    }

    [Test]
    public async Task TestEnterLockScope1000MultiThreaded() {
        AKBFlussExecutionDone done = new();
        var scopes = new AKBFlussExecutionDone.AKBFlussExecutionDoneDisposable[1000];

        Parallel.For(0, scopes.Length, i => {
            scopes[i] = done.EnterLockScope(out var isDone);
            if (isDone) {
                throw new InvalidOperationException("Execution started after completion tracking began.");
            }
        });

        await Assert.That(done.ExecutionCount).IsEqualTo(1000);

        var task = done.EnableCompleting();
        await Assert.That(task.IsCompleted).IsFalse();

        Parallel.For(0, scopes.Length, i => {
            scopes[i].Dispose();
        });

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        await Assert.That(task.IsCompleted).IsTrue();
        await task;

        Parallel.For(0, scopes.Length, i => {
            var scope = done.EnterLockScope(out var isDone);
            if (!isDone) {
                throw new InvalidOperationException("Execution started after completion.");
            }
        });

        await Assert.That(done.ExecutionCount).IsEqualTo(0);
    }
#endif
}
