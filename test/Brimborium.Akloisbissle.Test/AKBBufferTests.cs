namespace Brimborium.Akloisbissle;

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
            // await Assert.That(response.Content).IsEqualTo("Test0!,Test1!");
        }
        scopeServiceScope.Dispose();
        globalServiceProvider.Dispose();
    }
}

public class AKBBufferLogic001 {
    public async Task<List<int>> ExecuteAsync(int request, CancellationToken cancellation) {
        using (AKBCollectionDisposable collectionDisposable = new()) {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new(akbLogger);
            AKBValueSourceSink<int> parameter = new(nameof(parameter));
            AKBResultSinkList<int> resultSinkList = new(nameof(resultSinkList));
            parameter.Translate(resultSinkList, async (value, nextSource, executionContext, cancellation) => { 
                await nextSource.ProcessValue(value * 10, executionContext, cancellation).ConfigureAwait(false);
            }, collectionDisposable);
            for (int i = 0; i < request; i++) {
                await parameter.NextValue(i, executionContext, cancellation).ConfigureAwait(false);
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