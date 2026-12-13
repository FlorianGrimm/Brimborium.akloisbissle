namespace Brimborium.Akloisbissle.Naeschig;

public interface IAKBNWithScope {
    AKBNScope GetScope();
}
public class AKBNScope {
    public readonly Dictionary<AKBNName, AKBNValue> Values = new();

    public AKBNScope() {
    }

    
}