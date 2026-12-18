namespace Brimborium.Akloisbissle.Fluss;

[Serializable]
public class AKBAlreadyDoneException : Exception {
    public AKBAlreadyDoneException() {
    }

    public AKBAlreadyDoneException(string? message) : base(message) {
    }

    public AKBAlreadyDoneException(string? message, Exception? innerException) : base(message, innerException) {
    }
}

public sealed class AKBAggregateException : AggregateException {
    public AKBAggregateException() : base() { }
    public AKBAggregateException(IEnumerable<Exception> innerExceptions) : base(innerExceptions) { }
}