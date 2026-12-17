namespace Brimborium.Akloisbissle.Blocks;

public class AKBDeduplicateTests {
    [Test]
    public async Task TestSingle() {
        const int Count = 20;

        var cancellation = CancellationToken.None;
        using (AKBCollectionDisposable collectionDisposable = new()) {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);
            AKBValue<int> parameter = new(nameof(parameter));
            AKBDeduplicate<int, int> deduplicate = new(nameof(deduplicate), (i) => i % 2);
            collectionDisposable.Add(deduplicate);
            AKBTranslate<int, int> translateDelay = new(nameof(translateDelay),
                static async (i, next, executionContext, cancellation) => {
                    await Task.Delay(1, cancellation).ConfigureAwait(false);
                    await next.NextValue(i, executionContext, cancellation);
                });
            AKBResultSinkList<int> resultSinkHandled = new(nameof(resultSinkHandled));
            AKBTranslate<int, int> translateNegative = new(nameof(translateNegative),
                static async (i, next, executionContext, cancellation) => {
                    await next.NextValue(-i, executionContext, cancellation);
                });
            AKBResultSinkList<int> resultSinkSuperseded = new(nameof(resultSinkSuperseded));
            collectionDisposable.ConnectTo(parameter, deduplicate);

            collectionDisposable.ConnectTo(deduplicate.NextHandle, translateDelay);
            collectionDisposable.ConnectTo(translateDelay, resultSinkHandled);

            collectionDisposable.ConnectTo(deduplicate.NextSuperseded, translateNegative);
            collectionDisposable.ConnectTo(translateNegative, resultSinkSuperseded);
            for (int i = 0; i < Count; i++) {
                await parameter.NextValue(i, executionContext, cancellation);
            }
            await parameter.NextDone(false, executionContext, cancellation).ConfigureAwait(false);
            if (resultSinkHandled.TryGetValue(out var resultHandled)
                && resultSinkSuperseded.TryGetValue(out var resultSuperseded)) {
                await Assert.That(resultHandled).Count().IsGreaterThan(0);
                await Assert.That(resultSuperseded).Count().IsGreaterThan(0);
                await Assert.That(resultHandled.Count +           resultSuperseded.Count).IsEqualTo(Count);
                //for (int i = 0; i < Count; i++) { await Assert.That(result[i]).IsEqualTo(i); }
            } 
            
            if (resultSinkHandled.TryGetError(out var exceptions)) {
                throw new AggregateException(exceptions);
            }
            /*
            {
                var logItems = akbLogger.GetItems();
                await Assert.That(logItems).Count().IsGreaterThan(0);

                //var code = string.Join("+\r\n                ", logItems.Select(i => $"\"{i.Kind},{i.ConnectionPoint},{i.Value};\""));
                //var actual = string.Join("", logItems.Select(i => $"{i.Kind},{i.ConnectionPoint},{i.Value};"));
                var actual = string.Join("\r\n", logItems.Select(i => $"{i.Kind},{i.ConnectionPoint},{i.Value};"));
                await Assert.That(actual).IsEqualTo(
                    """
                    ProcessValue,parameter,0;
                    ProcessValue,deduplicate.NextHandle,0;
                    ProcessValue,translateDelay,0;
                    ProcessValue,parameter,1;
                    ProcessValue,parameter,2;
                    ProcessValue,parameter,3;
                    ProcessValue,parameter,4;
                    ProcessValue,parameter,5;
                    ProcessValue,parameter,6;
                    ProcessValue,parameter,7;
                    ProcessValue,parameter,8;
                    ProcessValue,parameter,9;
                    ProcessValue,parameter,10;
                    ProcessValue,parameter,11;
                    ProcessValue,parameter,12;
                    ProcessValue,parameter,13;
                    ProcessValue,parameter,14;
                    ProcessValue,parameter,15;
                    ProcessValue,parameter,16;
                    ProcessValue,parameter,17;
                    ProcessValue,parameter,18;
                    ProcessValue,parameter,19;
                    ProcessDone,parameter,;
                    ProcessValue,translateDelay,0;
                    ProcessValue,resultSinkHandled,0;
                    ProcessValue,deduplicate.NextHandle,1;
                    ProcessValue,translateDelay,1;
                    ProcessValue,translateDelay,1;
                    ProcessValue,resultSinkHandled,1;
                    ProcessValue,deduplicate.NextHandle,2;
                    ProcessValue,translateDelay,2;
                    ProcessValue,translateDelay,2;
                    ProcessValue,resultSinkHandled,2;
                    ProcessValue,deduplicate.NextSuperseded,3;
                    ProcessValue,translateNegative,3;
                    ProcessValue,translateNegative,-3;
                    ProcessValue,resultSinkSuperseded,-3;
                    ProcessValue,deduplicate.NextSuperseded,4;
                    ProcessValue,translateNegative,4;
                    ProcessValue,translateNegative,-4;
                    ProcessValue,resultSinkSuperseded,-4;
                    ProcessValue,deduplicate.NextSuperseded,5;
                    ProcessValue,translateNegative,5;
                    ProcessValue,translateNegative,-5;
                    ProcessValue,resultSinkSuperseded,-5;
                    ProcessValue,deduplicate.NextSuperseded,6;
                    ProcessValue,translateNegative,6;
                    ProcessValue,translateNegative,-6;
                    ProcessValue,resultSinkSuperseded,-6;
                    ProcessValue,deduplicate.NextSuperseded,7;
                    ProcessValue,translateNegative,7;
                    ProcessValue,translateNegative,-7;
                    ProcessValue,resultSinkSuperseded,-7;
                    ProcessValue,deduplicate.NextSuperseded,8;
                    ProcessValue,translateNegative,8;
                    ProcessValue,translateNegative,-8;
                    ProcessValue,resultSinkSuperseded,-8;
                    ProcessValue,deduplicate.NextSuperseded,9;
                    ProcessValue,translateNegative,9;
                    ProcessValue,translateNegative,-9;
                    ProcessValue,resultSinkSuperseded,-9;
                    ProcessValue,deduplicate.NextSuperseded,10;
                    ProcessValue,translateNegative,10;
                    ProcessValue,translateNegative,-10;
                    ProcessValue,resultSinkSuperseded,-10;
                    ProcessValue,deduplicate.NextSuperseded,11;
                    ProcessValue,translateNegative,11;
                    ProcessValue,translateNegative,-11;
                    ProcessValue,resultSinkSuperseded,-11;
                    ProcessValue,deduplicate.NextSuperseded,12;
                    ProcessValue,translateNegative,12;
                    ProcessValue,translateNegative,-12;
                    ProcessValue,resultSinkSuperseded,-12;
                    ProcessValue,deduplicate.NextSuperseded,13;
                    ProcessValue,translateNegative,13;
                    ProcessValue,translateNegative,-13;
                    ProcessValue,resultSinkSuperseded,-13;
                    ProcessValue,deduplicate.NextSuperseded,14;
                    ProcessValue,translateNegative,14;
                    ProcessValue,translateNegative,-14;
                    ProcessValue,resultSinkSuperseded,-14;
                    ProcessValue,deduplicate.NextSuperseded,15;
                    ProcessValue,translateNegative,15;
                    ProcessValue,translateNegative,-15;
                    ProcessValue,resultSinkSuperseded,-15;
                    ProcessValue,deduplicate.NextSuperseded,16;
                    ProcessValue,translateNegative,16;
                    ProcessValue,translateNegative,-16;
                    ProcessValue,resultSinkSuperseded,-16;
                    ProcessValue,deduplicate.NextSuperseded,17;
                    ProcessValue,translateNegative,17;
                    ProcessValue,translateNegative,-17;
                    ProcessValue,resultSinkSuperseded,-17;
                    ProcessValue,deduplicate.NextSuperseded,18;
                    ProcessValue,translateNegative,18;
                    ProcessValue,translateNegative,-18;
                    ProcessValue,resultSinkSuperseded,-18;
                    ProcessValue,deduplicate.NextSuperseded,19;
                    ProcessValue,translateNegative,19;
                    ProcessValue,translateNegative,-19;
                    ProcessValue,resultSinkSuperseded,-19;
                    ProcessDone,deduplicate.NextHandle,;
                    ProcessDone,translateDelay,;
                    ProcessDone,resultSinkHandled,;
                    ProcessDone,deduplicate.NextSuperseded,;
                    ProcessDone,translateNegative,;
                    ProcessDone,resultSinkSuperseded,;
                    """);
            }
            */
        }
    }


    [Test]
    public async Task TestMulti() {
        const int Count = 5;

        var cancellation = CancellationToken.None;
        using (AKBCollectionDisposable collectionDisposable = new()) {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);
            AKBValue<int> parameter = new(nameof(parameter));
            AKBDeduplicate<int, int> deduplicate = new(nameof(deduplicate), (i) => i % 2);
            collectionDisposable.Add(deduplicate);
            AKBTranslate<int, int> translateDelay = new(nameof(translateDelay),
                static async (i, next, executionContext, cancellation) => {
                    await Task.Delay(1, cancellation).ConfigureAwait(false);
                    await next.NextValue(i, executionContext, cancellation);
                });
            AKBResultSinkList<int> resultSinkHandled = new(nameof(resultSinkHandled));
            AKBTranslate<int, int> translateNegative = new(nameof(translateNegative),
                static async (i, next, executionContext, cancellation) => {
                    await next.NextValue(-i, executionContext, cancellation);
                });
            AKBResultSinkList<int> resultSinkSuperseded = new(nameof(resultSinkSuperseded));
            collectionDisposable.ConnectTo(parameter, deduplicate);

            collectionDisposable.ConnectTo(deduplicate.NextHandle, translateDelay);
            collectionDisposable.ConnectTo(translateDelay, resultSinkHandled);

            collectionDisposable.ConnectTo(deduplicate.NextSuperseded, translateNegative);
            collectionDisposable.ConnectTo(translateNegative, resultSinkSuperseded);
            List<Task> listTask = new();
            for (int i = 0; i < Count; i++) {
                var task = parameter.NextValue(i, executionContext, cancellation);
                listTask.Add(task);
            }
            foreach (var task in listTask) {
                await task.ConfigureAwait(false);
            }
            await parameter.NextDone(false, executionContext, cancellation).ConfigureAwait(false);
            if (resultSinkHandled.TryGetValue(out var resultHandled)
                && resultSinkSuperseded.TryGetValue(out var resultSuperseded)) {
                await Assert.That(resultHandled).Count().IsGreaterThan(0);
                await Assert.That(resultSuperseded).Count().IsGreaterThan(0);
                await Assert.That(resultHandled.Count + resultSuperseded.Count).IsEqualTo(Count);
                //for (int i = 0; i < Count; i++) { await Assert.That(result[i]).IsEqualTo(i); }
            }

            if (resultSinkHandled.TryGetError(out var exceptions)) {
                throw new AggregateException(exceptions);
            }
            /*
            {
                var logItems = akbLogger.GetItems();
                await Assert.That(logItems).Count().IsGreaterThan(0);

                //var code = string.Join("+\r\n                ", logItems.Select(i => $"\"{i.Kind},{i.ConnectionPoint},{i.Value};\""));
                //var actual = string.Join("", logItems.Select(i => $"{i.Kind},{i.ConnectionPoint},{i.Value};"));
                var actual = string.Join("\r\n", logItems.Select(i => $"{i.Kind},{i.ConnectionPoint},{i.Value};"));
                await Assert.That(actual).IsEqualTo(
                    """
                    ProcessValue,parameter,0;
                    ProcessValue,deduplicate.NextHandle,0;
                    ProcessValue,translateDelay,0;
                    ProcessValue,parameter,1;
                    ProcessValue,parameter,2;
                    ProcessValue,parameter,3;
                    ProcessValue,parameter,4;
                    ProcessDone,parameter,;
                    ProcessValue,translateDelay,0;
                    ProcessValue,resultSinkHandled,0;
                    ProcessValue,deduplicate.NextHandle,1;
                    ProcessValue,translateDelay,1;
                    ProcessValue,translateDelay,1;
                    ProcessValue,resultSinkHandled,1;
                    ProcessValue,deduplicate.NextHandle,2;
                    ProcessValue,translateDelay,2;
                    ProcessValue,translateDelay,2;
                    ProcessValue,resultSinkHandled,2;
                    ProcessValue,deduplicate.NextSuperseded,3;
                    ProcessValue,translateNegative,3;
                    ProcessValue,translateNegative,-3;
                    ProcessValue,resultSinkSuperseded,-3;
                    ProcessValue,deduplicate.NextSuperseded,4;
                    ProcessValue,translateNegative,4;
                    ProcessValue,translateNegative,-4;
                    ProcessValue,resultSinkSuperseded,-4;
                    ProcessDone,deduplicate.NextHandle,;
                    ProcessDone,translateDelay,;
                    ProcessDone,resultSinkHandled,;
                    ProcessDone,deduplicate.NextSuperseded,;
                    ProcessDone,translateNegative,;
                    ProcessDone,resultSinkSuperseded,;
                    """);
            }
            */
        }
    }
}
