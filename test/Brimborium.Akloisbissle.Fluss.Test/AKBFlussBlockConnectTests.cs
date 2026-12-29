namespace Brimborium.Akloisbissle.Fluss;

[RequiresUnreferencedCode("IsEquivalentTo")]
public class AKBFlussPlugConnectTests {
    [Test]
    public async Task AKBFlussPlugDone1to1() {
        AKBFlussLoggerToList loggerToList = new();
        using AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> a = new(nameof(a), blockLogger, default, default, default, default);
        AKBFlussPlug<int> b = new(nameof(b), blockLogger, default, default, default, default);
        AKBFlussResultList<int> c = new(nameof(c), blockLogger, default);
        AKBFlussResultList<int> d = new(nameof(d), blockLogger, default);
        var connectionAB = a.Next.Connect(b);
        var connectionBC = b.Next.Connect(c);
        var connectionCD = c.Next.Connect(d);

        await Assert.That(a.Next).IsSameReferenceAs(a.Next);
        await Assert.That(b.Next).IsSameReferenceAs(b.Next);

        await a.ProcessValueAsync(1, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.ProcessValueAsync(2, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.ProcessValueAsync(3, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.ProcessValueAsync(4, executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasIncomingConnection()).IsFalse();
        await Assert.That(a.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(b.HasIncomingConnection()).IsTrue();
        await Assert.That(b.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(connectionAB.ProcessMode.IsCompletedOrFinished()).IsFalse();

        await a.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasIncomingConnection()).IsFalse();
        await Assert.That(a.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(b.HasIncomingConnection()).IsFalse();
        await Assert.That(b.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(connectionAB.ProcessMode.IsCompletedOrFinished()).IsTrue();


        await a.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasIncomingConnection()).IsFalse();
        await Assert.That(a.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(b.HasIncomingConnection()).IsFalse();
        await Assert.That(b.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(connectionAB.ProcessMode.IsCompletedOrFinished()).IsTrue();

        await Assert.That(d.GetValue()).IsEquivalentTo([1, 2, 3, 4]);
    }

    [Test]
    public async Task AKBFlussPlugDone2to1() {
        AKBFlussLoggerToList loggerToList = new();
        using AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();
        AKBFlussPlug<int> a1 = new(nameof(a1), blockLogger, default, default, default, default);
        AKBFlussPlug<int> a2 = new(nameof(a2), blockLogger, default, default, default, default);
        AKBFlussPlug<int> b = new(nameof(b), blockLogger, default, default, default, default);

        var connectiona1b = a1.Next.Connect(b);
        var connectiona2b = a2.Next.Connect(b);

        await Assert.That(a1.HasIncomingConnection()).IsFalse();
        await Assert.That(a1.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(a2.HasIncomingConnection()).IsFalse();
        await Assert.That(a2.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(b.HasIncomingConnection()).IsTrue();
        await Assert.That(b.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(connectiona1b.ProcessMode.IsCompletedOrFinished()).IsFalse();
        await Assert.That(connectiona2b.ProcessMode.IsCompletedOrFinished()).IsFalse();

        await a1.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);
        await Assert.That(a1.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(a1.HasIncomingConnection()).IsFalse();
        await Assert.That(a1.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(a2.ProcessMode.IsCompletedOrFinished()).IsFalse();
        await Assert.That(a2.HasIncomingConnection()).IsFalse();
        await Assert.That(a2.Next.HasOutgoingConnection()).IsTrue();
        await Assert.That(b.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(b.HasIncomingConnection()).IsTrue();
        await Assert.That(b.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(connectiona1b.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(connectiona2b.ProcessMode.IsCompletedOrFinished()).IsFalse();

        await a2.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a1.HasIncomingConnection()).IsFalse();
        await Assert.That(a1.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(a2.HasIncomingConnection()).IsFalse();
        await Assert.That(a2.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(b.HasIncomingConnection()).IsFalse();
        await Assert.That(b.Next.HasOutgoingConnection()).IsFalse();
        await Assert.That(connectiona1b.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(connectiona2b.ProcessMode.IsCompletedOrFinished()).IsTrue();
    }
    [Test]
    public async Task AKBFlussPlugDone1to2to1() {
        using AKBDisposables disposables = new();

        AKBFlussLoggerToList loggerToList = new();
        using AKBExecutionContext executionContext = new(akbLogger: loggerToList, contextId: default, processCTS: default);
        AKBBlockLogger blockLogger = new();

        AKBFlussPlug<int> a = new(nameof(a), blockLogger, default, default, default, default); // a.DisposeWith(disposables);
        AKBFlussPlug<int> b1 = new(nameof(b1), blockLogger, default, default, default, default); // b1.DisposeWith(disposables);
        AKBFlussPlug<int> b2 = new(nameof(b2), blockLogger, default, default, default, default); // b2.DisposeWith(disposables);
        AKBFlussPlug<int> c = new(nameof(c), blockLogger, default, default, default, default); // c.DisposeWith(disposables);
        AKBFlussResultList<int> d = new(nameof(d), blockLogger, default); // d.DisposeWith(disposables);

        var connectionab1 = a.Next.Connect(b1);
        var connectionab2 = a.Next.Connect(b2);
        var connectionb1c = b1.Next.Connect(c);
        var connectionb2c = b2.Next.Connect(c);
        var connectioncd = c.Next.Connect(d);

        await a.ProcessValueAsync(1, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.ProcessValueAsync(41, executionContext, CancellationToken.None).ConfigureAwait(false);
        await a.ProcessDoneAsync(executionContext, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(b1.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(b2.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(c.ProcessMode.IsCompletedOrFinished()).IsTrue();
        await Assert.That(d.ProcessMode.IsCompletedOrFinished()).IsTrue();

        await Assert.That(d.GetValue()).IsEquivalentTo([1, 1, 41, 41]);
    }

}
