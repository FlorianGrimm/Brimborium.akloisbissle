namespace Brimborium.Akloisbissle.SQLGeneration;

public record AKBCSharpName(
    string NamespaceName,
    string Name,
    string FullName
    ) {
    public static AKBCSharpName Create(
        string namespaceName,
        string name
        ) {
            string fullName = (namespaceName is { Length:>0})?$"{namespaceName}.{name}":name;
            return new AKBCSharpName(namespaceName, name, fullName);
        }
}
