namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNParameter : AKBNNamedObject {
    protected AKBNValue? _Value;

    public AKBNParameter(AKBNName name, List<AKBNRequirement>? listRequirement = default) : base(name) {
        if (listRequirement is { Count: > 0 }) {
            this.ListRequirement.AddRange(listRequirement);
        }
    }

    public List<AKBNRequirement> ListRequirement { get; } = [];

    public AKBNValue? GetValue() {
        return _Value;
    }

    public void SetValue(AKBNValue? value) {
        _Value = value;
    }
}

public class AKBNParameter<T> : AKBNParameter {
    public AKBNParameter(AKBNName name) : base(name) {
    }

    public AKBNValue<T>? GetValueT() {
        return (AKBNValue<T>?)this._Value;
    }

    public void SetValueT(AKBNValue<T>? value) {
        _Value = value;
    }
}
