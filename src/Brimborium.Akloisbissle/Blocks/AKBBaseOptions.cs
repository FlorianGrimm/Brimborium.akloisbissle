namespace Brimborium.Akloisbissle.Blocks;

public class AKBBaseOptions {
    public int MaxDegreeOfParallelism { get; set; } = 1;

    public static (int cnt, SemaphoreSlim executeLock) CreateExecuteLock(
        AKBBaseOptions? options
        ) {
        var value = options?.MaxDegreeOfParallelism ?? 1;
        var cnt = (value <= 0) ? 1 : value;
        return (cnt:cnt, executeLock:new SemaphoreSlim(cnt, cnt));
    }
}
