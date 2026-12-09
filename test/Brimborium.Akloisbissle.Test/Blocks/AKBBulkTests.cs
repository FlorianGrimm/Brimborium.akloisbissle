using Brimborium.Akloisbissle.Utility;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBBulkTests {
    [Test]
    public async Task EmitsFullAndPartialBatchesAtCompletion() {
        using AKBCollectionDisposable collectionDisposable = new();
        using AKBBulk<int> bulk = new(
            name: "bulk",
            options: new AKBBulkOptions { ChannelSize = -1, MaxBufferSize = 2 }
            );
        AKBResultSinkList<List<int>> sink = new("batches");
        AKBLoggerToList akbLogger = new();
        AKBExecutionContext executionContext = new([akbLogger]);

        bulk.ConnectTo(sink, collectionDisposable);

        await bulk.ProcessValue(1, executionContext, CancellationToken.None);
        await bulk.ProcessValue(2, executionContext, CancellationToken.None);
        await bulk.ProcessValue(3, executionContext, CancellationToken.None);
        await bulk.ProcessValue(4, executionContext, CancellationToken.None);
        await bulk.ProcessValue(5, executionContext, CancellationToken.None);
        await bulk.ProcessDone(false, executionContext, CancellationToken.None);

        await Assert.That(sink.TryGetValue(out var batches)).IsTrue();
        _ = batches ?? throw new NullReferenceException("batches is null");
        await Assert.That(batches).Count().IsEqualTo(3);
        var batchesFlat = batches.SelectMany(l => l).ToArray();
        await Assert.That(batchesFlat).IsEquivalentTo([1, 2, 3, 4, 5]);
    }

    [Test]
    public async Task UnboundedBulkEmitsOneBatchAtCompletion() {
        using AKBCollectionDisposable collectionDisposable = new();
        using AKBBulk<int> bulk = new(
            name: "bulk",
            options: new AKBBulkOptions { ChannelSize = -1, MaxBufferSize = -1 });
        AKBResultSinkList<List<int>> sink = new("batches");
        AKBLoggerToList akbLogger = new();
        AKBExecutionContext executionContext = new([akbLogger]);


        bulk.ConnectTo(sink, collectionDisposable);

        await bulk.ProcessValue(10, executionContext, CancellationToken.None);
        await bulk.ProcessValue(20, executionContext, CancellationToken.None);
        await bulk.ProcessValue(30, executionContext, CancellationToken.None);
        await bulk.ProcessDone(false, executionContext, CancellationToken.None);

        await Assert.That(sink.TryGetValue(out var batches)).IsTrue();
        await Assert.That(batches ?? throw new NullReferenceException("batches is null")).Count().IsGreaterThanOrEqualTo(1);
        var allItems = batches.SelectMany(b => b).ToList();
        await Assert.That(allItems).IsEquivalentTo([10, 20, 30]);
    }

    [Test]
    public async Task ProcessErrorPropagatesToConnectedSink() {
        using AKBCollectionDisposable collectionDisposable = new();
        using AKBBulk<int> bulk = new(
            name: "bulk",
            options: new AKBBulkOptions { ChannelSize = -1, MaxBufferSize = 2 });
        AKBResultSinkList<List<int>> sink = new("batches");
        AKBLoggerToList akbLogger = new();
        AKBExecutionContext executionContext = new([akbLogger]);
        InvalidOperationException error = new("bulk error");

        bulk.ConnectTo(sink, collectionDisposable);

        await bulk.ProcessError(error, executionContext, CancellationToken.None);

        await Assert.That(sink.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors ?? throw new NullReferenceException("errors is null")).Count().IsEqualTo(1);
        await Assert.That(errors[0]).IsSameReferenceAs(error);
    }
}
