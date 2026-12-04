namespace Brimborium.Akloisbissle;

public class AKBResultSinkListTests {
    [Test]
    public async Task CollectsValuesAndTracksCompletion() {
        AKBResultSinkList<int> sink = new("list");
        AKBExecutionContext executionContext = new(new AKBLoggerToList());

        await sink.ProcessValue(10, executionContext, CancellationToken.None);
        await sink.ProcessValue(20, executionContext, CancellationToken.None);
        await sink.ProcessDone(false, executionContext, CancellationToken.None);

        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetValue(out var values)).IsTrue();
        await Assert.That(values).IsEquivalentTo([10, 20]);
    }

    [Test]
    public async Task IgnoresValuesAfterCompletionAndTracksErrors() {
        AKBResultSinkList<int> sink = new("list");
        AKBExecutionContext executionContext = new(new AKBLoggerToList());

        await sink.ProcessDone(false, executionContext, CancellationToken.None);
        await sink.ProcessValue(10, executionContext, CancellationToken.None);
        await sink.ProcessError(new InvalidOperationException("test error"), executionContext, CancellationToken.None);

        await Assert.That(sink.TryGetValue(out _)).IsFalse();
        await Assert.That(sink.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors).Count().IsEqualTo(1);
        await Assert.That(errors[0].Message).IsEqualTo("test error");
    }
}
