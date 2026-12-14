namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBCSharpGenerator {

    public static void GetCSClassAKBSqlDefinitionCollection(
        AKBCollectionInfomation collectionInfomation,
        AKBCSharpClassInfomation classInfomation,
        AKBCSharpName name,
        StringBuilder code) {
        var classNameDataName = classInfomation.Name.Name;
        var classNameDataFullName = classInfomation.Name.FullName;

        code.AppendLine($"namespace {name.NamespaceName};");
        code.AppendLine("");
        code.AppendLine($"public partial class {name.Name} : AKBSqlDefinitionCollection {{");
        code.AppendLine("");
        code.AppendLine("     /// <summary>");
        code.AppendLine($"    /// Gets the a instance of the {name.Name} class.");
        code.AppendLine("     /// </summary>");
        code.AppendLine($"    public static {name.Name} Instance {{ get; }} = new();");
        code.AppendLine("");
        code.AppendLine("     /// <summary>");
        code.AppendLine($"    /// The order of the columns in the {collectionInfomation.Name.QName} table.");
        code.AppendLine("     /// </summary>");
        code.AppendLine($"    public enum ColumnOrder {{");
        // public enum HeroOrder {
        code.AppendLinesJoin(
            lines: classInfomation.ListProperty.Select(p => p.PropertyName),
            prefix: "        ",
            join: ","
            );
        code.AppendLine($"    }}");
        code.AppendLine("");
        foreach (var property in classInfomation.ListProperty) {
            //var column = collectionInfomation.ListAllColumn.Single(c => c.Name == property.Column.Name);
            var column = property.SQLMember;
            var valueDefinition = column.GetAKBValueDefinition();
            int? maximumLengthQ = null;
            if (valueDefinition is AKBCSharpNativeTypeInfomation nativeTypeInfomation
                && nativeTypeInfomation.ExtraConstructorArguments is { Length: > 0 } extraConstructorArguments) {
                if (extraConstructorArguments.Contains("MaxLength")) {
                    maximumLengthQ = property.SQLMember.MaximumLength;
                }
            }
            if (maximumLengthQ is { } maximumLength) {
                code.AppendLine($"    public readonly {valueDefinition.Name.FullName} Column{property.PropertyName} = new(\"{property.SQLMember.Name}\", (int)ColumnOrder.{property.PropertyName}, {maximumLength});");
            } else {
                code.AppendLine($"    public readonly {valueDefinition.Name.FullName} Column{property.PropertyName} = new(\"{property.SQLMember.Name}\", (int)ColumnOrder.{property.PropertyName});");
            }
        }
        code.AppendLine("");
        code.AppendLine($"    public {name.Name}() : base(\"{collectionInfomation.Name.SchemaName}\", \"{collectionInfomation.Name.Name}\") {{");
        code.AppendLine("        this.ListColumn = [");
        code.AppendLinesJoin(
            classInfomation.ListProperty.Select(property => $"this.Column{property.PropertyName}"),
            join: ",",
            prefix: "            "
            );
        code.AppendLine("        ];");
        code.AppendLine("");
        code.AppendLine("    }");
        code.AppendLine("}");
        code.AppendLine("");

        if (collectionInfomation is AKBTableBaseInfomation or AKBViewInfomation) {
            code.AppendLine($"public partial class {name.Name} {{");
            code.AppendLine($"    public async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<{classNameDataFullName}>> ReadAsync(Microsoft.Data.SqlClient.SqlDataReader reader, global::System.Threading.CancellationToken cancellation) {{");
            code.AppendLine($"        global::System.Collections.Generic.List<{classNameDataFullName}> result = new ();");
            code.AppendLine($"        while (await reader.ReadAsync(cancellation).ConfigureAwait(false)) {{");
            code.AppendLine($"            await reader.IsDBNullAsync(this.ListColumn.Length - 1).ConfigureAwait(false);");
            code.AppendLine($"            var item = new {classNameDataFullName}(");
            code.AppendLinesJoin(
                lines: classInfomation.ListProperty.Select(property => $"{property.PropertyName}: this.Column{property.PropertyName}.Read(reader).Value"),
                join: ",",
                prefix: "                ",
                suffix: ""
                );
            code.AppendLine($"                );");
            code.AppendLine($"            result.Add(item);");
            code.AppendLine($"            ");
            code.AppendLine($"        }}");
            code.AppendLine($"        return result;");
            code.AppendLine("    }");
            code.AppendLine("}");
            code.AppendLine("");
        }
        if (collectionInfomation is AKBUserDefinedTableInfomation) {
            code.AppendLine($"public partial class {name.Name} {{");
            code.AppendLine($"    public AKBListSqlDataRecord ConvertStructuredSchema(global::System.Collections.Generic.IEnumerable<{classNameDataFullName}> listItem) {{");
            code.AppendLine("        var listSource = this.GetStructuredSchema();");
            code.AppendLine("        foreach (var item in listItem) {");
            code.AppendLine("            listSource.NewRecord()");
            foreach (var property in classInfomation.ListProperty) {
                code.AppendLine($"                .Set(this.Column{property.PropertyName}, item.{property.PropertyName})");
            }
            code.AppendLine("            ;");
            code.AppendLine("        }");
            code.AppendLine("        return listSource;");
            code.AppendLine("    }");
            code.AppendLine("}");
        }
    }
}
