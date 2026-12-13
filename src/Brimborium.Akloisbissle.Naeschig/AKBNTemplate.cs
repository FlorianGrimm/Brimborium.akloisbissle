using System.Text;

namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNTemplate : IAKBNWithScope {
    private readonly AKBNScope _Scope = new();

    public AKBNTemplate() {

    }

    public AKBNScope GetScope() => this._Scope;

    public virtual void Render(
        AKBNOutput output
        ) {
    }
}

public class AKBNOutput {
    private readonly StringBuilder _Output = new StringBuilder();

    public AKBNOutput() { }

    public StringBuilder Output => this._Output;
}

public class AKBNFileOutput {
    public AKBNParameter<string> RelativePath { get; } = new AKBNParameter<string>(nameof(RelativePath));
    public AKBNParameter<string> FileName { get; } = new AKBNParameter<string>(nameof(FileName));

    public virtual void Render(
        AKBNOutput output
        ) {
    }
}
