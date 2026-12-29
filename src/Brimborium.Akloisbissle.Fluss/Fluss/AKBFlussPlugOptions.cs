namespace Brimborium.Akloisbissle.Fluss;

public record class AKBFlussPlugOptions(
    bool OnErrorSetDone,
    int MaxDegreeOfParallelism
) {

    public static AKBFlussPlugOptions Zero { get { return Nested.Zero; } }
    public static AKBFlussPlugOptions One { get { return Nested.One; } }
    public static AKBFlussPlugOptions Cpu { get { return Nested.Cpu; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBFlussPlugOptions Zero = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: 0);

        internal static readonly AKBFlussPlugOptions One = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: 1);

        internal static readonly AKBFlussPlugOptions Cpu = new AKBFlussPlugOptions(
            OnErrorSetDone: false,
            MaxDegreeOfParallelism: System.Environment.ProcessorCount);
    }

    public AKBFlussPlugOptions EnsureMinimumMaxDOP(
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