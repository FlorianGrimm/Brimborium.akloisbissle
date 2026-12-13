namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNInstance : IAKBNWithScope {
    private readonly AKBNScope _Scope = new();
    public AKBNScope GetScope() => this._Scope;

    public AKBNInstance() {
    }
}
