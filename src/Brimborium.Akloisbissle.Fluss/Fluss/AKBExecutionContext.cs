namespace Brimborium.Akloisbissle.Fluss;

public class AKBExecutionContext {
    public AKBExecutionContext(
        string? contextId
        ) {
        if (contextId is { Length: > 0 }) {
            this.ContextId = contextId;
        } else {
            this.ContextId = System.Guid.NewGuid().ToString("N");
        }
    }

    public string ContextId { get; }
}
