namespace Brimborium.Akloisbissle; 

[Serializable]
public class AKBAlreadyDoneException : Exception {
    public AKBAlreadyDoneException() {
    }

    public AKBAlreadyDoneException(string? message) : base(message) {
    }

    public AKBAlreadyDoneException(string? message, Exception? innerException) : base(message, innerException) {
    }
}
