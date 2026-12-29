namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussIfTests {

    [Test]
    public async Task AKBFlussIfTrueNoValue() {
        AKBFlussLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> input = new(nameof(input), blockLogger, default, default, default, default);
        AKBFlussIf<int, int> sut = new(
            nameof(sut), blockLogger,
            static async (value, e, n, c) => {
                if (value % 2 == 0) {
                    await n.NextTrue.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                } else {
                    await n.NextFalse.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                }
            },
            default,
            default,
            default
        );
        AKBFlussResultLast<int> caseTrue = new(default, nameof(caseTrue), blockLogger);
        AKBFlussResultLast<int> caseFalse = new(default, nameof(caseFalse), blockLogger);

        var connectioninput = input.Next.Connect(sut);
        var connectiontrue = sut.NextTrue.Connect(caseTrue);
        var connectionfalse = sut.NextFalse.Connect(caseFalse);

        await Assert.That(input.HasIncomingConnection()).IsFalse();
        await Assert.That(input.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(caseTrue.HasIncomingConnection()).IsTrue();
        await Assert.That(caseTrue.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(caseFalse.HasIncomingConnection()).IsTrue();
        await Assert.That(caseFalse.Next.HasOutgoingConnection()).IsFalse();

        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);
        await Assert.That(caseTrue.TryGetValue(out _)).IsFalse();
        await Assert.That(caseFalse.TryGetValue(out _)).IsFalse();
    }


    [Test]
    public async Task AKBFlussIfTrueValueTrue() {
        AKBFlussLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> input = new(nameof(input), blockLogger, default, default, default, default);
        AKBFlussIf<int, int> sut = new(
            nameof(sut), blockLogger,
            static async (value, e, n, c) => {
                if (value % 2 == 0) {
                    await n.NextTrue.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                } else {
                    await n.NextFalse.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                }
            },
            default,
            default,
            default
        );
        AKBFlussResultLast<int> caseTrue = new(default, nameof(caseTrue), blockLogger);
        AKBFlussResultLast<int> caseFalse = new(default, nameof(caseFalse), blockLogger);

        input.Next.Connect(sut);
        sut.NextTrue.Connect(caseTrue);
        sut.NextFalse.Connect(caseFalse);

        await input.ProcessValueAsync(2, executionContext, CancellationToken.None).ConfigureAwait(false);

        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(caseTrue.TryGetValue(out var value)).IsTrue();
        await Assert.That(caseFalse.TryGetValue(out _)).IsFalse();
        await Assert.That(value).IsEqualTo(2);
    }


    [Test]
    public async Task AKBFlussIfTrueValueFalse() {
        AKBFlussLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> input = new(nameof(input), blockLogger, default, default, default, default);
        AKBFlussIf<int, int> sut = new(
            nameof(sut), blockLogger,
            static async (value, e, n, c) => {
                if (value % 2 == 0) {
                    await n.NextTrue.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                } else {
                    await n.NextFalse.ProcessValueAsync(value, e, c).ConfigureAwait(false);
                }
            },
            default,
            default,
            default
        );
        AKBFlussResultLast<int> caseTrue = new(default, nameof(caseTrue), blockLogger);
        AKBFlussResultLast<int> caseFalse = new(default, nameof(caseFalse), blockLogger);

        input.Next.Connect(sut);
        sut.NextTrue.Connect(caseTrue);
        sut.NextFalse.Connect(caseFalse);

        await input.ProcessValueAsync(1, executionContext, CancellationToken.None).ConfigureAwait(false);

        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(caseTrue.TryGetValue(out _)).IsFalse();
        await Assert.That(caseFalse.TryGetValue(out var value)).IsTrue();
        await Assert.That(value).IsEqualTo(1);
    }

}
