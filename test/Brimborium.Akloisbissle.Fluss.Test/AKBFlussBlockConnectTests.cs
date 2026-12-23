namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussPlugConnectTests {


#if false
    [Test]
    public async Task AKBFlussPlugDone1to1() {
        AKBLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> a = new(nameof(a), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussPlug<int> b = new(nameof(b), blockLogger, AKBFlussPlugOptions.Cpu);

        var connectionAB = a.Connect(b);

        await Assert.That(a.HasSourceConnection()).IsFalse();
        await Assert.That(a.HasTargetConnection()).IsTrue();
        await Assert.That(b.HasSourceConnection()).IsTrue();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectionAB.IsDone).IsFalse();

        await a.NextDoneAsync(false, executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasSourceConnection()).IsFalse();
        await Assert.That(a.HasTargetConnection()).IsFalse();
        await Assert.That(b.HasSourceConnection()).IsFalse();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectionAB.IsDone).IsTrue();


        await a.NextDoneAsync(false, executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasSourceConnection()).IsFalse();
        await Assert.That(a.HasTargetConnection()).IsFalse();
        await Assert.That(b.HasSourceConnection()).IsFalse();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectionAB.IsDone).IsTrue();
    }

    [Test]
    public async Task AKBFlussPlugDone2to1() {
        AKBLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> a1 = new(nameof(a1), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussPlug<int> a2 = new(nameof(a2), blockLogger, AKBFlussPlugOptions.Cpu);
        AKBFlussPlug<int> b = new(nameof(b), blockLogger, AKBFlussPlugOptions.Cpu);

        var connectiona1b = a1.Connect(b);
        var connectiona2b = a2.Connect(b);

        await Assert.That(a1.HasSourceConnection()).IsFalse();
        await Assert.That(a1.HasTargetConnection()).IsTrue();
        await Assert.That(a2.HasSourceConnection()).IsFalse();
        await Assert.That(a2.HasTargetConnection()).IsTrue();
        await Assert.That(b.HasSourceConnection()).IsTrue();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectiona1b.IsDone).IsFalse();
        await Assert.That(connectiona2b.IsDone).IsFalse();

        await a1.NextDoneAsync(false, executionContext, CancellationToken.None).ConfigureAwait(false);
        await Assert.That(a1.IsDone).IsTrue();
        await Assert.That(a1.HasSourceConnection()).IsFalse();
        await Assert.That(a1.HasTargetConnection()).IsFalse();
        await Assert.That(a2.IsDone).IsFalse();
        await Assert.That(a2.HasSourceConnection()).IsFalse();
        await Assert.That(a2.HasTargetConnection()).IsTrue();
        await Assert.That(b.IsDone).IsFalse();
        await Assert.That(b.HasSourceConnection()).IsTrue();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectiona1b.IsDone).IsTrue();
        await Assert.That(connectiona2b.IsDone).IsFalse();

        await a2.NextDoneAsync(false, executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a1.HasSourceConnection()).IsFalse();
        await Assert.That(a1.HasTargetConnection()).IsFalse();
        await Assert.That(a2.HasSourceConnection()).IsFalse();
        await Assert.That(a2.HasTargetConnection()).IsFalse();
        await Assert.That(b.HasSourceConnection()).IsFalse();
        await Assert.That(b.HasTargetConnection()).IsFalse();
        await Assert.That(connectiona1b.IsDone).IsTrue();
        await Assert.That(connectiona2b.IsDone).IsTrue();
    }
    [Test]
    public async Task AKBFlussPlugDone1to2to1() {
        using AKBDisposables disposables = new();

        AKBLoggerToList loggerToList = new();
        AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default);
        AKBBlockLogger blockLogger = new();

        AKBFlussPlug<int> a = new(nameof(a), blockLogger, AKBFlussPlugOptions.Cpu); a.DisposeWith(disposables);
        AKBFlussPlug<int> b1 = new(nameof(b1), blockLogger, AKBFlussPlugOptions.Cpu); b1.DisposeWith(disposables);
        AKBFlussPlug<int> b2 = new(nameof(b2), blockLogger, AKBFlussPlugOptions.Cpu); b2.DisposeWith(disposables);
        AKBFlussPlug<int> c = new(nameof(c), blockLogger, AKBFlussPlugOptions.Cpu); c.DisposeWith(disposables);
        AKBFlussResultList<int> d = new(default, nameof(d), blockLogger, AKBFlussPlugOptions.Cpu); d.DisposeWith(disposables);

        var connectionab1 = a.Connect(b1);
        var connectionab2 = a.Connect(b2);
        var connectionb1c = b1.Connect(c);
        var connectionb2c = b2.Connect(c);
        var connectioncd = c.Connect(d);

        await a.NextValueAsync(1, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.NextValueAsync(41, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.NextDoneAsync(false, executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.IsDone).IsTrue();
        await Assert.That(b1.IsDone).IsTrue();
        await Assert.That(b2.IsDone).IsTrue();
        await Assert.That(c.IsDone).IsTrue();
        await Assert.That(d.IsDone).IsTrue();

        await Assert.That(d.GetValue()).IsEquivalentTo([1, 41]);
    }

#endif
}
