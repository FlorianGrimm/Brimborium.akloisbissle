namespace Brimborium.Akloisbissle.Fluss;

public sealed class AKBBlockResult<TValue>  {
    public readonly string Name;
    public readonly AKBBlockLogger BlockLogger;
    public readonly AKBSourceOptions Options;

    public AKBBlockResult(
        string name, AKBBlockLogger blockLogger, AKBSourceOptions options
        ) {
        this.Name = name;
        this.BlockLogger = blockLogger;
        this.Options = options;
    }
}