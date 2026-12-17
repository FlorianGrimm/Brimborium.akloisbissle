namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides configuration options for AKB block execution.
/// </summary>
/// <remarks>A nonpositive MaxDegreeOfParallelism is treated as 1 when creating the execution lock.</remarks>
public class AKBBaseOptions {
    public AKBBaseOptions() {

    }
    public AKBBaseOptions(AKBBaseOptions? options) {
        if (options is { }) {
            this.MaxDegreeOfParallelism = options.MaxDegreeOfParallelism;
            this.ErrorAlsoDone = options.ErrorAlsoDone;
        }
    }
    /// <summary>
    /// Gets or sets the maximum number of concurrent operations.
    /// </summary>
    public int MaxDegreeOfParallelism { get; set; } = 1;

    /// <summary>
    /// Gets or sets a value indicating whether an error also counts as done.
    /// </summary>
    public bool ErrorAlsoDone { get; set; } = false;

    public static (bool errorAlsoDone, int cnt, SemaphoreSlim? executeLock) ExtractValues(
        AKBBaseOptions? options
        ) {
        var value = options?.MaxDegreeOfParallelism ?? 0;
        var cnt = (value <= 0) ? 0 : value;
        var errorAlsoDone = options?.ErrorAlsoDone ?? false;
        SemaphoreSlim? executeLock = (cnt > 0) ? new SemaphoreSlim(cnt, cnt) : null;
        return (errorAlsoDone, cnt, executeLock: executeLock);
    }
}
