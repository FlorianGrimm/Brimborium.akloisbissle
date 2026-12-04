namespace Brimborium.Akloisbissle.Services;

public sealed class AKBCollectionDisposable : IDisposable {
    private readonly List<IDisposable> _Disposables = new();
    public void Add(IDisposable disposable) {
        this._Disposables.Add(disposable);
    }

    public void Dispose() {
        foreach (var item in this._Disposables) {
            item.Dispose();
        }
        this._Disposables.Clear();
    }
}
