namespace Brimborium.Akloisbissle;

[Serializable]
public class AKBStopException : Exception {
    public AKBStopException() {
    }

    public AKBStopException(string? message) : base(message) {
    }

    public AKBStopException(string? message, Exception? innerException) : base(message, innerException) {
    }
}
