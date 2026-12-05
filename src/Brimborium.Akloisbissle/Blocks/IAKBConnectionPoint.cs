namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Handles input, error and termination
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IAKBConnectionPoint {
    /// <summary>
    /// Get the name
    /// </summary>
    /// <returns>the name.</returns>
    string GetName();
}

/// <summary>
/// Represents a named connection point.
/// </summary>
public class AKBConnectionPoint : IAKBConnectionPoint {
    protected readonly string _Name;

    /// <summary>
    /// Initializes a new instance of the AKBConnectionPoint class with the specified name.
    /// </summary>
    /// <param name="name">The name of the connection point.</param>
    protected AKBConnectionPoint(string name) {
        this._Name = name;
    }

    /// <inheritdoc />
    public string GetName() => this._Name;
}