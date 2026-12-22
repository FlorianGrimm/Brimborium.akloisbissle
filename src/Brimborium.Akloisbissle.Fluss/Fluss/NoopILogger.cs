namespace Brimborium.Akloisbissle.Fluss;

public sealed class NoopILogger : ILogger {

    public static NoopILogger Default { get { return Nested.Default; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly NoopILogger Default = new NoopILogger();
    }

    public NoopILogger() { }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull { return default; }

    public bool IsEnabled(LogLevel logLevel) { return false; }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) { }
}