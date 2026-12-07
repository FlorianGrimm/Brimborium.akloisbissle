using Brimborium.Akloisbissle.Blocks;
using Brimborium.Akloisbissle.Services;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBTranslateTests {
    [Test]
    public async Task Test001() {
        using AKBCollectionDisposable collectionDisposable = new();
        AKBValue<int> parameter = new(name: nameof(parameter));
        AKBResultSinkList<int> sink = new(name: "batches");
        {
            parameter.Translate(
                name: "*10",
                nextSource: sink,
                collectionDisposable: collectionDisposable,
                translateValue: static async (value, next, executionContext, cancellation) => {
                    await next.NextValue(value * 10, executionContext, cancellation);
                });
        }

        {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);

            await parameter.ProcessValue(1, executionContext, CancellationToken.None);
            await parameter.ProcessValue(2, executionContext, CancellationToken.None);
            await parameter.ProcessValue(3, executionContext, CancellationToken.None);
            await parameter.ProcessValue(4, executionContext, CancellationToken.None);
            await parameter.ProcessValue(5, executionContext, CancellationToken.None);
            await parameter.ProcessDone(false, executionContext, CancellationToken.None);
        }

        await Assert.That(sink.TryGetValue(out var batches)).IsTrue();
        await Assert.That(batches).IsEquivalentTo([10, 20, 30, 40, 50]);
    }
}
