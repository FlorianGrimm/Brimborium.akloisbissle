namespace Brimborium.Akloisbissle.Fluss;

public record class AKBBlockOptions(
    bool OnErrorSetDone,
    int MaxDegreeOfParallelism
    ) {

    public static AKBBlockOptions Default { get { return Nested.Instance; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBBlockOptions Instance = new AKBBlockOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: System.Environment.ProcessorCount);
    }

    public AKBBlockOptions EnsureMinimumMaxDOP(
        int minimumMaxDegreeOfParallelism
        ) {
        if (this.MaxDegreeOfParallelism < minimumMaxDegreeOfParallelism) {
            return this with { MaxDegreeOfParallelism = minimumMaxDegreeOfParallelism };
        } else {
            return this;
        }
    }
}
