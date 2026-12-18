namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBDisposables : IDisposable {
    private readonly List<IDisposable> _ListDisposable = new();

    private void Dispose(bool disposing) {
        if (disposing) {
            while (0 < this._ListDisposable.Count) {
                var index = this._ListDisposable.Count - 1;
                var disposable = this._ListDisposable[index];
                this._ListDisposable.RemoveAt(index);
                disposable.Dispose();
            }
        } else {
            this._ListDisposable.Clear();
        }
    }

    ~AKBDisposables() {
        this.Dispose(disposing: false);
    }

    public void Dispose() {
        this.Dispose(disposing: true);
        System.GC.SuppressFinalize(this);
    }

    public AKBDisposables Add(IDisposable disposable) {
        this._ListDisposable.Add(disposable);
        return this;
    }

    public AKBDisposables AddRange(IEnumerable<IDisposable> disposables) { 
        this._ListDisposable.AddRange(disposables);
        return this;
    }
}
