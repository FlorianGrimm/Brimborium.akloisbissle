namespace Brimborium.Akloisbissle.Fluss; 
public class AKBFlussBlockConnectTests {
    [Test]
    public async Task AKBFlussBlockConnect001() {
        AKBFlussBlockConnect<int> a = new("a", default);
        AKBFlussBlockConnect<int> b = new("b", default);
        AKBFlussBlockConnect<int> c = new("c", default);
        AKBAsyncDisposables disposables = new();
        a.Connect(b).DisposeWith(disposables);
        b.Connect(c).DisposeWith(disposables);
        
    }
}
