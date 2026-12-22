namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBAsyncDisposables : IAsyncDisposable, IDisposable {
    private readonly List<IAsyncDisposable> _ListDisposable = new();

    public async ValueTask DisposeAsync() {
        while (0 < this._ListDisposable.Count) {
            var index = this._ListDisposable.Count - 1;
            var disposable = this._ListDisposable[index];
            this._ListDisposable.RemoveAt(index);
            await disposable.DisposeAsync();
        }
    }

    private void Dispose(bool disposing) {
        if (disposing) {
            while (0 < this._ListDisposable.Count) {
                var index = this._ListDisposable.Count - 1;
                var disposable = this._ListDisposable[index];
                this._ListDisposable.RemoveAt(index);
                disposable.DisposeAsync().GetAwaiter().GetResult();
            }
        } else {
            this._ListDisposable.Clear();
        }
    }

    ~AKBAsyncDisposables() {
        if (0 < this._ListDisposable.Count) {
            this.Dispose(disposing: false);
        }
    }

    public void Dispose() {
        if (0 < this._ListDisposable.Count) {
            this.Dispose(disposing: true);
        }
        System.GC.SuppressFinalize(this);
    }

    public AKBAsyncDisposables Add(IAsyncDisposable disposable) {
        this._ListDisposable.Add(disposable);
        return this;
    }

    public AKBAsyncDisposables AddRange(IEnumerable<IAsyncDisposable> disposables) {
        this._ListDisposable.AddRange(disposables);
        return this;
    }
}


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


public static class AKBDisposablesExtension {
    extension<TDisposable>(TDisposable disposable) where TDisposable : IDisposable {
        public TDisposable DisposeWith(AKBDisposables disposables) {
            disposables.Add(disposable);
            return disposable;
        }
    }

    extension<TAsyncDisposable>(TAsyncDisposable asyncDisposable) where TAsyncDisposable : IAsyncDisposable {
        public TAsyncDisposable DisposeWith(AKBAsyncDisposables asyncDisposables) {
            asyncDisposables.Add(asyncDisposable);
            return asyncDisposable;
        }
    }
}