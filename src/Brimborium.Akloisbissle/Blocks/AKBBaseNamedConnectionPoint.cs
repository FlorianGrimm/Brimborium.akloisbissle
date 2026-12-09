namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Provides a base class for named connection points.
/// </summary>
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public abstract class AKBBaseNamedConnectionPoint : IAKBConnectionPoint {
    protected readonly string Name;

    protected AKBBaseNamedConnectionPoint(string name) {
        this.Name = name;
    }

    /// <inheritdoc/>
    public string GetName() => this.Name;

    /// <inheritdoc/>
    public override string ToString() => this.Name;

    private string GetDebuggerDisplay() => this.Name;
}
