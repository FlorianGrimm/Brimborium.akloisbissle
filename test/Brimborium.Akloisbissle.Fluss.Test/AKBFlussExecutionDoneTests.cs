namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussExecutionDoneTests {
    
    [Test]
    public async Task SetDoneNoExecution() {
        AKBFlussExecutionDone done = new();
        await Assert.That(done.ExecutionCount).IsEqualTo(0);
        using (var locked = done.EnterLockScope(out var isDone)) {
            await Assert.That(isDone).IsFalse();
            await Assert.That(locked.IsDone).IsFalse();
            await Assert.That(done.ExecutionCount).IsEqualTo(1);

            if (locked.IsDone) {
                throw new AKBAlreadyDoneException();
            } else {
                await Task.CompletedTask;
            }
        }
        await Assert.That(done.ExecutionCount).IsEqualTo(0);

        var taskDone = done.EnableCompleting();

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
}