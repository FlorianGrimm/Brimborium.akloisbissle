namespace Brimborium.Akloisbissle.Fluss;

public class AKBFlussBlockConnectTests {
    [Test]
    public async Task AKBFlussBlockConnect001() {
        AKBConnectionPoint<int> a = new();
        AKBConnectionPoint<int> b = new();
        
        //AKBConnectionPoint<int> c = new();
        
        var connectionAB = a.Connect(b);
        
        await Assert.That(a.HasSourceConnection()).IsFalse();
        await Assert.That(a.HasTargetConnection()).IsTrue();
        await Assert.That(b.HasSourceConnection()).IsTrue();
        await Assert.That(b.HasTargetConnection()).IsFalse();

        await a.NextDoneAsync(false, CancellationToken.None).ConfigureAwait(false);

        await Assert.That(a.HasSourceConnection()).IsFalse();
        await Assert.That(a.HasTargetConnection()).IsFalse();
        await Assert.That(b.HasSourceConnection()).IsFalse();
        await Assert.That(b.HasTargetConnection()).IsFalse();

        //AKBBlockTransform<int, int> blockTransform1 = new();
        //AKBBlockTransform<int, string> blockTransform2 = new();
        //blockTransform2.Input.Connect(blockTransform1.Output);

        //AKBConnectionSink<int> a = new("a", new(), AKBSinkOptions.Default);
        //AKBConnectionSink<string> b = new("b", new(), AKBSinkOptions.Default);
        //AKBConnectionSink<int> c = new("c", new(), AKBSinkOptions.Default);
        //AKBAsyncDisposables disposables = new();
        //var connection = a.Connect(b, new AKBTransformation<int, string>(i => i.ToString()))
        //    .DisposeWith(disposables);
        //var executionContext = new AKBExecutionContext(null, null);
        //await b.NextDoneAsync(false, executionContext, CancellationToken.None);
        //await a.NextDoneAsync(false, executionContext, CancellationToken.None);
        //await connection.DisposeAsync();
        //a.Connect(b).DisposeWith(disposables);
        //b.Connect(c).DisposeWith(disposables);

    }
}
