namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNNamedObject {
    public AKBNNamedObject(AKBNName name) {
        this.Name = name;
    }

    public AKBNName Name { get; }

    public List<AKBNValue> ListMilieu { get; } = [];
}
