namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides configuration options for AKB block execution.
/// </summary>
/// <remarks>A nonpositive MaxDegreeOfParallelism is treated as 1 when creating the execution lock.</remarks>
public class AKBBaseOptions {
    /// <summary>
    /// Gets or sets the maximum number of concurrent operations.
    /// </summary>
    public int MaxDegreeOfParallelism { get; set; } = 1;

    /// <summary>
    /// Gets or sets a value indicating whether an error also counts as done.
    /// </summary>
    public bool ErrorAlsoDone { get; set; } = false;

    public static (bool errorAlsoDone, int cnt, SemaphoreSlim executeLock) ExtractValues(
        AKBBaseOptions? options
        ) {
        var value = options?.MaxDegreeOfParallelism ?? 1;
        var cnt = (value <= 0) ? 1 : value;
        var errorAlsoDone = options?.ErrorAlsoDone ?? false;
        return (errorAlsoDone, cnt, executeLock: new SemaphoreSlim(cnt, cnt));
    }
}
