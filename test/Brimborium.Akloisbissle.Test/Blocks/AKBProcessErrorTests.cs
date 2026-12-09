using Brimborium.Akloisbissle.Utility;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBProcessErrorTests {
    /*
    [Test]
    public async Task StopCompletesBulkWithoutForwardingError() {
        using AKBCollectionDisposable connections = new();
        using AKBBulk<int> bulk = new(nameof(bulk));
        AKBResultSinkList<List<int>> sink = new(nameof(sink));
        AKBLoggerToList logger = new();
        AKBExecutionContext context = new([logger]);
        AKBStopException stop = new("stop");
        bulk.ConnectTo(sink, connections);

        await bulk.ProcessValue(7, context, CancellationToken.None);
        await bulk.ProcessError(stop, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));
        await bulk.ProcessDone(false, context, CancellationToken.None);

        await Assert.That(bulk.GetIsDone()).IsTrue();
        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out _)).IsFalse();
        await Assert.That(sink.TryGetValue(out var batches)).IsTrue();
        await Assert.That(batches!.SelectMany(x => x).ToArray()).IsEquivalentTo([7]);
        await Assert.That(logger.GetItems().Count(x => ReferenceEquals(x.Error, stop))).IsEqualTo(1);
    }
    */

    [Test]
    public async Task ErrorAlsoDoneForwardsErrorThenCompletesBulk() {
        using AKBCollectionDisposable connections = new();
        using AKBBulk<int> bulk = new(name: nameof(bulk), options: new AKBBulkOptions { ErrorAlsoDone = true });
        AKBResultSinkList<List<int>> sink = new(nameof(sink));
        AKBLoggerToList logger = new();
        AKBExecutionContext context = new([logger]);
        InvalidOperationException error = new("failure");
        bulk.ConnectTo(sink, connections);

        await bulk.ProcessError(error, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));

        await Assert.That(bulk.GetIsDone()).IsTrue();
        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors![0]).IsSameReferenceAs(error);
        var events = logger.GetItems().Where(x => x.ConnectionPoint == "sink").Select(x => x.Kind).ToArray();
        await Assert.That(string.Join(",", events)).IsEqualTo("ProcessError,ProcessDone");
    }

    [Test]
    public async Task OrdinaryErrorDoesNotCompleteByDefault() {
        using AKBCollectionDisposable connections = new();
        using AKBBuffer<int> buffer = new(nameof(buffer));
        AKBResultSinkList<int> sink = new(nameof(sink));
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        buffer.ConnectTo(sink, connections);

        await buffer.ProcessError(new InvalidOperationException("failure"), context, CancellationToken.None);
        await Assert.That(buffer.GetIsDone()).IsFalse();
        await Assert.That(sink.TryGetError(out _)).IsTrue();
        await buffer.ProcessValue(42, context, CancellationToken.None);
        await buffer.ProcessDone(false, context, CancellationToken.None);
        await Assert.That(sink.TryGetValue(out var values)).IsTrue();
        await Assert.That(values!).IsEquivalentTo([42]);
    }

    /*
    [Test]
    public async Task TranslateProcessErrorStopCompletesWithoutForwardingError() {
        using AKBCollectionDisposable connections = new();
        AKBTranslate<int, int> translate = new(
            name: nameof(translate),
            translateValue: (_, _, _, _) => Task.CompletedTask);
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        translate.ConnectTo(sink, connections);

        await translate.ProcessError(new AKBStopException(), context, CancellationToken.None)
            .WaitAsync(TimeSpan.FromSeconds(5));

        await Assert.That(translate.GetIsDone()).IsTrue();
        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out _)).IsFalse();
    }
    */

    /*
    [Test]
    public async Task TranslateStopFromValueCompletesWithoutForwardingError() {
        using AKBCollectionDisposable connections = new();
        AKBTranslate<int, int> translate = new(
            name: nameof(translate),
            translateValue: (_, _, _, _) => throw new AKBStopException("stop"));
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        translate.ConnectTo(sink, connections);

        await translate.ProcessValue(1, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));

        await Assert.That(translate.GetIsDone()).IsTrue();
        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out _)).IsFalse();
    }
    */

    [Test]
    public async Task TranslateErrorAlsoDonePropagatesCallbackFailure() {
        using AKBCollectionDisposable connections = new();
        InvalidOperationException error = new("translate failure");
        AKBTranslate<int, int> translate = new(
            name: nameof(translate),
            translateValue: (_, _, _, _) => throw error,
            options: new AKBBaseOptions { ErrorAlsoDone = true });
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        translate.ConnectTo(sink, connections);

        await translate.ProcessValue(1, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));

        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors![0]).IsSameReferenceAs(error);
    }

    /*
    [Test]
    public async Task StopWaitsForAdmittedValuesAndCompletesOnce() {
        using AKBCollectionDisposable connections = new();
        TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AKBTranslate<int, int> translate = new(
            name: "translate",
            translateValue: async (value, next, context, cancellation) => {
                started.TrySetResult();
                await release.Task.WaitAsync(cancellation);
                await next.NextValue(value, context, cancellation);
            },
            options: new AKBBaseOptions { MaxDegreeOfParallelism = 2 });
        AKBResultSinkList<int> sink = new("sink");
        AKBLoggerToList logger = new();
        AKBExecutionContext context = new([logger]);
        translate.ConnectTo(sink, connections);

        var first = translate.ProcessValue(1, context, CancellationToken.None);
        try {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var second = translate.ProcessValue(2, context, CancellationToken.None);
            var stop = translate.ProcessError(new AKBStopException(), context, CancellationToken.None);
            var done = translate.ProcessDone(false, context, CancellationToken.None);
            await Assert.That(stop.IsCompleted).IsFalse();
            release.TrySetResult();
            await Task.WhenAll(first, second, stop, done).WaitAsync(TimeSpan.FromSeconds(5));
        } finally {
            release.TrySetResult();
        }

        await Assert.That(sink.TryGetValue(out var values)).IsTrue();
        await Assert.That(string.Join(",", values!)).IsEqualTo("1,2");
        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(logger.GetItems().Count(x => x.ConnectionPoint == "sink" && x.Kind == AKBLoggerItemKind.ProcessDone)).IsEqualTo(1);
    }
    */

    /*
    [Test]
    public async Task ErrorHandlerFailureIsReportedAfterCompletion() {
        using AKBCollectionDisposable connections = new();
        InvalidOperationException handlerFailure = new("handler failure");
        AKBTranslate<int, int> translate = new(
            name: "translate",
            translateValue: (_, _, _, _) => Task.CompletedTask,
            translateError: (_, _, _, _) => throw handlerFailure,
            translateDone: null,
            options: new AKBBaseOptions { ErrorAlsoDone = true });
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        translate.ConnectTo(sink, connections);

        InvalidOperationException? caught = null;
        try {
            await translate.ProcessError(new Exception("original"), context, CancellationToken.None)
                .WaitAsync(TimeSpan.FromSeconds(5));
        } catch (InvalidOperationException error) {
            caught = error;
        }

        await Assert.That(caught).IsSameReferenceAs(handlerFailure);
        await Assert.That(sink.GetIsDone()).IsTrue();
    }
    */

    /*
    [Test]
    public async Task CancelledCompletionWaitDoesNotAbandonCleanup() {
        using AKBCollectionDisposable connections = new();
        using CancellationTokenSource cancellation = new();
        TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AKBTranslate<int, int> translate = new(
            name: "translate",
            translateValue: async (value, next, context, token) => {
                started.TrySetResult();
                await release.Task;
                await next.NextValue(value, context, token);
            }
        );
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        translate.ConnectTo(sink, connections);

        var value = translate.ProcessValue(1, context, CancellationToken.None);
        try {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var done = translate.ProcessDone(false, context, cancellation.Token);
            cancellation.Cancel();
            bool cancelled = false;
            try {
                await done;
            } catch (OperationCanceledException) {
                cancelled = true;
            }
            await Assert.That(cancelled).IsTrue();
        } finally {
            release.TrySetResult();
        }
        await value.WaitAsync(TimeSpan.FromSeconds(5));
        await translate.ProcessDone(false, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));
        await Assert.That(sink.GetIsDone()).IsTrue();
    }
    */

    [Test]
    public async Task TranslateExtensionAppliesErrorAlsoDone() {
        using AKBCollectionDisposable connections = new();
        AKBValue<int> source = new("source");
        AKBResultSinkList<int> sink = new("sink");
        AKBExecutionContext context = new([new AKBLoggerToList()]);
        InvalidOperationException error = new("failure");
        source.Translate(
            name: "translate",
            collectionDisposable: connections,
            nextSource: sink,
            translateValue: (_, _, _, _) => Task.CompletedTask,
            options: new AKBBaseOptions { ErrorAlsoDone = true });

        await source.NextError(error, context, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));

        await Assert.That(sink.GetIsDone()).IsTrue();
        await Assert.That(sink.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors![0]).IsSameReferenceAs(error);
    }
}
