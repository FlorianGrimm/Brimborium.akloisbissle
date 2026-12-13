namespace Brimborium.Akloisbissle.SQLGeneration;

public record AKBSqlName(
    string SchemaName,
    string Name,
    string FullName,
    string QName
    ) { 
    public static AKBSqlName CreateForObject(string schemaName, string name) {
        return new AKBSqlName(
            schemaName,
            name,
            $"{schemaName}.{name}",
            $"[{schemaName}].[{name}]");
    }
    public static AKBSqlName ForTable(Table value) {
        return new AKBSqlName(
            value.Schema,
            value.Name,
            $"{value.Schema}.{value.Name}",
            $"[{value.Schema}].[{value.Name}]");
    }
    public static AKBSqlName ForTableType(UserDefinedTableType value) {
        return new AKBSqlName(
            value.Schema,
            value.Name,
            $"{value.Schema}.{value.Name}",
            $"[{value.Schema}].[{value.Name}]");
    }

    public static AKBSqlName ForView(View value) {
        return new AKBSqlName(
            value.Schema,
            value.Name,
            $"{value.Schema}.{value.Name}",
            $"[{value.Schema}].[{value.Name}]");
    }

    public static AKBSqlName ForColumn(Column value) {
        return new AKBSqlName(
            string.Empty,
            value.Name,
            value.Name,
            $"[{value.Name}]");
    }

    public static AKBSqlName ForStoredProcedure(StoredProcedure value) {
        return new AKBSqlName(
            value.Schema,
            value.Name,
            $"{value.Schema}.{value.Name}",
            $"[{value.Schema}].[{value.Name}]");
    }
}
