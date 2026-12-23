namespace Brimborium.Akloisbissle.Fluss;

public record AKBSourceOptions() {
    public static AKBSourceOptions Default { get { return Nested.Instance; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBSourceOptions Instance = new AKBSourceOptions();
    }
}