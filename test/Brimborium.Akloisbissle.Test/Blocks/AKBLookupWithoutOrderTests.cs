namespace Brimborium.Akloisbissle.Blocks;

public class AKBLookupWithoutOrderTestsTests {
    [Test]
    public async Task AKBLookupWithoutOrderTestsTest001() {
        AKBValue<string> sourceItem = new(name: nameof(sourceItem));
        AKBValue<string> sourceLookup = new(name: nameof(sourceLookup));

        AKBResultSinkList<string> sinkSuccess = new(name: nameof(sinkSuccess));
        AKBResultSinkList<string> sinkFailed = new(name: nameof(sinkFailed));

        AKBLookupWithoutOrder<string, string, string, string> lookup = new(
            getItemKey: (item) => item.Substring(0, 1),
            getLookupKey: (item) => item.Substring(0, 1),
            map: static async (item, lookup, success, failed, executionContext, cancellation) => {
                await success.NextValue($"{item}-{lookup}", executionContext, cancellation).ConfigureAwait(false);
            },
            name: "lookup",
            new AKBBaseOptions() { MaxDegreeOfParallelism = 1 }
        );

        AKBExecutionContext executionContext = new();
        executionContext.CollectionDisposable.ConnectTo(sourceItem, lookup.SourceItem);
        executionContext.CollectionDisposable.ConnectTo(sourceLookup, lookup.SourceLookup);
        executionContext.CollectionDisposable.ConnectTo(lookup.NextSuccess, sinkSuccess);
        executionContext.CollectionDisposable.ConnectTo(lookup.NextFailed, sinkFailed);
        CancellationToken cancellation = CancellationToken.None;
        await sourceItem.NextValue("A1", executionContext, cancellation);
        await sourceItem.NextValue("A2", executionContext, cancellation);
        await sourceItem.NextValue("B1", executionContext, cancellation);
        await sourceLookup.NextValue("Aaaaaa", executionContext, cancellation);
        await sourceLookup.NextValue("Bbbbbb", executionContext, cancellation);
        await sourceItem.NextValue("B2", executionContext, cancellation);
        await sourceItem.NextValue("C1", executionContext, cancellation);


        await sourceItem.NextDone(false, executionContext, cancellation);
        await sourceLookup.NextDone(false, executionContext, cancellation);

        await Assert.That(sinkSuccess.TryGetValue(out var valueSuccess)).IsTrue();
        await Assert.That(sinkFailed.TryGetValue(out var valueFailed)).IsTrue();

        await Assert.That(valueSuccess).IsEquivalentTo(new[] { "A1-Aaaaaa", "A2-Aaaaaa", "B1-Bbbbbb", "B2-Bbbbbb" });
        await Assert.That(valueFailed).IsEquivalentTo(new[] { "C1" });

    }
}
