using Brimborium.Akloisbissle.Utility;

namespace Brimborium.Akloisbissle.Blocks;

public class AKBResultSinkListTests {
    [Test]
    public async Task AKBResultSinkLastTest001() {
        using AKBCollectionDisposable collectionDisposable = new();
        AKBValue<int> parameterValue = new(nameof(parameterValue));
        AKBResultSinkList<string> result = new(name: nameof(result));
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
            await Assert.That(resultValue).IsEquivalentTo(["2", "4", "42"]);
            await Assert.That(result.TryGetError(out _)).IsFalse();
        }
    }

    [Test]
    public async Task ProcessErrorCollectsMultipleErrors() {
        AKBResultSinkList<int> result = new(name: nameof(result));
        AKBLoggerToList akbLogger = new();
        AKBExecutionContext executionContext = new([akbLogger]);
        InvalidOperationException firstError = new("first");
        ArgumentException secondError = new("second");

        await result.ProcessError(firstError, executionContext, CancellationToken.None);
        await result.ProcessError(secondError, executionContext, CancellationToken.None);

        await Assert.That(result.TryGetError(out var errors)).IsTrue();
        await Assert.That(errors ?? throw new NullReferenceException("errors is null")).Count().IsEqualTo(2);
        await Assert.That(errors[0]).IsSameReferenceAs(firstError);
        await Assert.That(errors[1]).IsSameReferenceAs(secondError);
        await Assert.That(akbLogger.GetItems()).Count().IsEqualTo(2);
    }
}
