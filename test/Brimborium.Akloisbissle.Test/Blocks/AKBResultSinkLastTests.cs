using Brimborium.Akloisbissle.Utility;

namespace Brimborium.Akloisbissle.Blocks;
public class AKBResultSinkLastTests {
    [Test]
    public async Task AKBResultSinkLastTest001() {
        using AKBCollectionDisposable collectionDisposable = new();
        AKBValue<int> parameterValue = new(nameof(parameterValue));
        AKBResultSinkLast<string> result = new(name: nameof(result));
        {

            AKBResultSink<string> resultValue = new(name: nameof(resultValue));
            AKBParameterSource<int> parameterSource = new(
                onValue: (value, executionContext, cancellation) =>
                    resultValue.NextValue((value * 2).ToString(), executionContext, cancellation),
                onError: resultValue.NextError,
                onDone: resultValue.NextDone,
                name: nameof(parameterSource));
            collectionDisposable.ConnectTo(parameterValue, parameterSource);
            collectionDisposable.ConnectTo(resultValue, result);
        }

        {
            AKBLoggerToList akbLogger = new();
            AKBExecutionContext executionContext = new([akbLogger]);

            CancellationTokenSource cts = new();
            await parameterValue.NextValue(1, executionContext, cts.Token).ConfigureAwait(false);
            await parameterValue.NextValue(2, executionContext, cts.Token).ConfigureAwait(false);
            await parameterValue.NextValue(21, executionContext, cts.Token).ConfigureAwait(false);
            await parameterValue.NextDone(false, executionContext, cts.Token).ConfigureAwait(false);

            await Assert.That(result.TryGetValue(out var resultValue)).IsTrue();
            await Assert.That(resultValue).IsEqualTo("42");
            await Assert.That(result.TryGetError(out _)).IsFalse();
        }
    }
}
