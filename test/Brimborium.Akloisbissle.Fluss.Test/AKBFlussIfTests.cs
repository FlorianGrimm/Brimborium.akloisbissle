namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussIfTests {

#if false

    [Test]
    public async Task AKBFlussIfTrue() {
        AKBLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> input = new(nameof(input), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussIf<int, int> sut = new(
            static async (value, e, n, c) => {
                if (value % 2 == 0) {
                    await n.NextTrue.NextValueAsync(value, e, c).ConfigureAwait(false);
                } else {
                    await n.NextFalse.NextValueAsync(value, e, c).ConfigureAwait(false);
                }
            },
            default,
            default,
        nameof(sut), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussResultLast<int> caseTrue = new(default, nameof(caseTrue), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussResultLast<int> caseFalse = new(default, nameof(caseFalse), blockLogger, AKBFlussPlugOptions.Cpu);

        var connectioninput = input.Connect(sut);
        var connectiontrue = sut.NextTrue.Connect(caseTrue);
        var connectionfalse = sut.NextFalse.Connect(caseFalse);

        await Assert.That(input.HasSourceConnection()).IsFalse();
        await Assert.That(input.HasTargetConnection()).IsTrue();
        await Assert.That(caseTrue.HasSourceConnection()).IsTrue();
        await Assert.That(caseTrue.HasTargetConnection()).IsFalse();
        await Assert.That(caseFalse.HasSourceConnection()).IsTrue();
        await Assert.That(caseFalse.HasTargetConnection()).IsFalse();
        await Assert.That(connectioninput.GetIsDone()).IsFalse();
        await Assert.That(connectiontrue.GetIsDone()).IsFalse();
        await Assert.That(connectionfalse.GetIsDone()).IsFalse();

        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(input.HasSourceConnection()).IsFalse();
        await Assert.That(input.HasTargetConnection()).IsFalse();
        await Assert.That(caseTrue.HasSourceConnection()).IsFalse();
        await Assert.That(caseTrue.HasTargetConnection()).IsFalse();
        await Assert.That(caseFalse.HasSourceConnection()).IsFalse();
        await Assert.That(caseFalse.HasTargetConnection()).IsFalse();
        await Assert.That(connectioninput.GetIsDone()).IsTrue();
        await Assert.That(connectiontrue.GetIsDone()).IsTrue();
        await Assert.That(connectionfalse.GetIsDone()).IsTrue();


        await input.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(input.HasSourceConnection()).IsFalse();
        await Assert.That(input.HasTargetConnection()).IsFalse();
        await Assert.That(caseTrue.HasSourceConnection()).IsFalse();
        await Assert.That(caseTrue.HasTargetConnection()).IsFalse();
        await Assert.That(caseFalse.HasSourceConnection()).IsFalse();
        await Assert.That(caseFalse.HasTargetConnection()).IsFalse();
        await Assert.That(connectioninput.GetIsDone()).IsTrue();
        await Assert.That(connectiontrue.GetIsDone()).IsTrue();
        await Assert.That(connectionfalse.GetIsDone()).IsTrue();
    }

#endif

}
