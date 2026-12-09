namespace Brimborium.Akloisbissle.SQLAlly;

public class DBNullException : System.Exception {
    public DBNullException() { }
    public DBNullException(string message) : base(message) {
    }
}
