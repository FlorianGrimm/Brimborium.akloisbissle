namespace Brimborium.Akloisbissle.Naeschig;

public sealed class AKBNName : IEquatable<AKBNName> {
    private readonly AKBNNameCache _Cache;
    public readonly string Name;

    public AKBNName(
        AKBNNameCache cache,
        string name
        ) {
        this._Cache = cache;
        this.Name = name;
    }

    public override string ToString() => this.Name;

    public override int GetHashCode() => this.Name.GetHashCode();

    public override bool Equals(object? obj) => obj is AKBNName other && this.Equals(other);

    public bool Equals(AKBNName? other) {
        if (other is null) { return false; }
        if (object.ReferenceEquals(this, other)) { return true; }
        if (object.ReferenceEquals(this._Cache, other._Cache)) {
            return object.ReferenceEquals(this.Name, other.Name);
        } else { 
            return string.Equals(this.Name, other.Name, StringComparison.Ordinal);
        }
    }

    public static implicit operator string(AKBNName name) => name.Name;

    public static implicit operator AKBNName(string name) => AKBNNameCacheDefault.CreateName(name);
}

public sealed class AKBNNameCacheDefault {
    // https://csharpindepth.com/articles/singleton
    public static AKBNNameCache Instance { get { return Nested.Instance; } }

    private class Nested {
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static Nested() { }

        internal static readonly AKBNNameCache Instance = new AKBNNameCache();
    }

    public static AKBNName CreateName(string name) {
        return Nested.Instance.Create(name);
    }
}

public sealed class AKBNNameCache {
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, AKBNName> _Cache = new();

    public AKBNNameCache() {
        this._Factory = this.Factory;
    }

    private AKBNName Factory(string name) => new AKBNName(this, name);
    private readonly Func<string, AKBNName> _Factory;
    public AKBNName Create(string name) {
        return this._Cache.GetOrAdd(name, this._Factory);
    }
}