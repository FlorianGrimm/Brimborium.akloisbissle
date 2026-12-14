namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBCSharpGenerator {
    public static void GetCSPocoClass(
            AKBCollectionInfomation? collectionInfomation,
            AKBCSharpClassInfomation classInfomation,
            StringBuilder code
        ) {
        var namespaceName = classInfomation.Name.NamespaceName;
        var className = classInfomation.Name.Name;

        code.AppendLine($"namespace {namespaceName};");
        code.AppendLine("");
        code.AppendLine($"public partial class {className} {{");
        foreach (var property in classInfomation.ListProperty) {
            code.AppendLine($"    /// <summary>");
            code.AppendLine($"    /// Gets or sets the {property.PropertyName} - {property.SQLMember.SqlDataTypeCodeNullOrNotNull}.");
            code.AppendLine($"    /// </summary>");
            code.AppendLine($"    public {property.PropertyType.Name.FullName} {property.PropertyName} {{ get; set }}");
            code.AppendLine("    ");
        }
        code.AppendLine("}");
    }
}
