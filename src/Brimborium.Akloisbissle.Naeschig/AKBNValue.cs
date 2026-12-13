namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNValue : AKBNNamedObject {
    public AKBNValue(AKBNName name) : base(name) {
    }

    public List<AKBNValue> ListAmbience { get; } = new();
}

public class AKBNValue<T> : AKBNValue {
    public AKBNValue(AKBNName name, T value) : base(name) {
        this.Value = value;
    }

    public T Value { get; set; }
}
