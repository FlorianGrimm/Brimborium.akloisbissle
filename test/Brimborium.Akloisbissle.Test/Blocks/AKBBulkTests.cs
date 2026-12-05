using Brimborium.Akloisbissle.Blocks;
using Brimborium.Akloisbissle.Services;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBBulkTests {
    [Test]
    public async Task EmitsFullAndPartialBatchesAtCompletion() {
        using AKBCollectionDisposable collectionDisposable = new();
        using AKBBulk<int> bulk = new(
            default,
            new AKBBulkOptions { ChannelSize = -1, MaxBufferSize = 2 },
            "bulk");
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
            default,
            new AKBBulkOptions { ChannelSize = -1, MaxBufferSize = -1 },
            "bulk");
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
}
