namespace Brimborium.Akloisbissle.Fluss;

public readonly struct AKBMaxDegreeOfParallelism {
    public readonly int Value;
    public readonly System.Threading.SemaphoreSlim? Lock;
    public AKBMaxDegreeOfParallelism(int value) {
        this.Value = value;
        if (value <= 0) {
            this.Lock = null;
        } else {
            this.Lock = new System.Threading.SemaphoreSlim(value, value);
        }
    }

    public Task WaitValueAsync(CancellationToken cancellation) {
        if (this.Lock is { } lockObj) {
            return lockObj.WaitAsync(cancellation);
        } else {
            return Task.CompletedTask;
        }
    }

    public void ReleaseValue() {
        if (this.Lock is { } lockObj) {
            lockObj.Release();
        }
    }

    public async Task WaitDoneAsync(CancellationToken cancellation) {
        if (this.Lock is { } lockObj) {
            int cntWait = 0;
            try {
                for (int idx = 0; idx < this.Value; idx++) {
                    await lockObj.WaitAsync(cancellation);
                    cntWait++;
                }
            } catch (System.Exception error) {
                if (0 < cntWait) {
                    for (int i = 0; i < cntWait; i++) {
                        lockObj.Release();
                    }
                }
                throw;
            }
        }
    }

    public void ReleaseDone() {
        if (this.Lock is { } lockObj) {
            for (int i = 0; i < this.Value; i++) {
                lockObj.Release();
            }
        }
    }
}
