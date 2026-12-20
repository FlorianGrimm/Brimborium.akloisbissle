namespace Brimborium.Akloisbissle.Fluss;

public record class AKBSinkOptions(
    bool OnErrorSetDone,
    int MaxDegreeOfParallelism
    ) {

    public static AKBSinkOptions Default { get { return Nested.Instance; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBSinkOptions Instance = new AKBSinkOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: System.Environment.ProcessorCount);
    }

    public AKBSinkOptions EnsureMinimumMaxDOP(
        int minimumMaxDegreeOfParallelism
        ) {
        if (this.MaxDegreeOfParallelism < minimumMaxDegreeOfParallelism) {
            return this with { MaxDegreeOfParallelism = minimumMaxDegreeOfParallelism };
        } else {
            return this;
        }
    }
}

//