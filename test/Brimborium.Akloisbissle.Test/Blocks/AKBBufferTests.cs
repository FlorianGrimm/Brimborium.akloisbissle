using Brimborium.Akloisbissle.Blocks;
using Brimborium.Akloisbissle.Services;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBBufferTests {
    [Test]
    public async Task Test001() {
        ServiceProvider globalServiceProvider;
        {
            ServiceCollection serviceBuilder = new();
            serviceBuilder.AddBrimboriumAkloisbissle();
            serviceBuilder.AddBrimboriumAkloisbissleTest();
            serviceBuilder.AddLogging(loggingBuilder => {
                loggingBuilder.AddConsole();
            });
            globalServiceProvider = serviceBuilder.BuildServiceProvider();
        }
        var scopeServiceScope = globalServiceProvider.CreateScope();
        var scopeServiceProvider = scopeServiceScope.ServiceProvider;
        {
            CancellationToken cancellation = CancellationToken.None;
            var logic = scopeServiceProvider.GetRequiredService<AKBBufferLogic001>();
            var response = await logic.ExecuteAsync(100, cancellation).ConfigureAwait(false);
            var actual = string.Join(",", response);
            var expected = string.Join(",", Enumerable.Range(0, 100).Select(i => i * 10));
            await Assert.That(actual).IsEqualTo(expected);
        }
        scopeServiceScope.Dispose();
        globalServiceProvider.Dispose();
    }
}

[Injectio.Attributes.RegisterScoped]
public class AKBBufferLogic001 {
    public async Task<List<int>> ExecuteAsync(int request, CancellationToken cancellation) {
        using (AKBCollectionDisposable collectionDisposable = new()) {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);
            AKBValue<int> parameter = new(nameof(parameter));
            AKBBuffer<int> buffer = new(nameof(buffer));
            collectionDisposable.Add(buffer);
            AKBResultSinkList<int> resultSinkList = new(nameof(resultSinkList));
            collectionDisposable.ConnectTo(parameter, buffer);
            collectionDisposable.ConnectTo(buffer, resultSinkList);
            for (int i = 0; i < request; i++) {
                await parameter.NextValue(i * 10, executionContext, cancellation).ConfigureAwait(false);
            }
            await parameter.NextDone(false, executionContext, cancellation).ConfigureAwait(false);
            if (resultSinkList.TryGetValue(out var result)) {
                return result;
            }
            if (resultSinkList.TryGetError(out var exceptions)) {
                throw new AggregateException(exceptions);
            }
            return new();
        }
    }
}
