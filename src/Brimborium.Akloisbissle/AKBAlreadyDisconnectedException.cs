namespace Brimborium.Akloisbissle;

[Serializable]
public class AKBAlreadyDisconnectedException : Exception {
    public AKBAlreadyDisconnectedException() {
    }

    public AKBAlreadyDisconnectedException(string? message) : base(message) {
    }

    public AKBAlreadyDisconnectedException(string? message, Exception? innerException) : base(message, innerException) {
    }
}

