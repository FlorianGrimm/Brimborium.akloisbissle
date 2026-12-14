namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBCSharpGenerator {
    public static void GetCSPocoRecord(
            AKBCollectionInfomation? collectionInfomation,
            AKBCSharpClassInfomation classInfomation,
            StringBuilder code
        ) {
        var namespaceName = classInfomation.Name.NamespaceName;
        var className = classInfomation.Name.Name;

        code.AppendLine($"namespace {namespaceName};");
        code.AppendLine("");
        code.AppendLine($"/// <summary>");
        code.AppendLine($"/// {collectionInfomation?.Name.QName}");
        code.AppendLine($"/// </summary>");
        foreach (var property in classInfomation.ListProperty) {
            code.AppendLine($"/// <param name=\"{property.PropertyName}\">{property.PropertyName} - {property.SQLMember.SqlDataTypeCode}</param>");
        }
        code.AppendLine($"public partial record class {className} (");
        code.AppendLinesJoin(
            lines: classInfomation.ListProperty.Select(property => $"{property.PropertyType.Name.FullName} {property.PropertyName}"),
            join: ",",
            prefix: "    ",
            suffix: ""
            );
        code.AppendLine(");");
    }
}
