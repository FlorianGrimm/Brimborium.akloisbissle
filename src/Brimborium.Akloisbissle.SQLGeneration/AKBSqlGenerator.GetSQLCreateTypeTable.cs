namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBSqlGenerator {
    public static void GetSQLCreateTypeTable(
        AKBTableInfomation tableInfomation,
        string tvpName,
        StringBuilder result
        ) {
        {
            result
                .AppendLine($"CREATE TYPE {tvpName} AS TABLE")
                .AppendLine("(");
        }
        {
            foreach (var column in tableInfomation.ListReadWrite) {
                result.AppendLine($"  [{column.Name}] {column.SqlDataTypeCodeNullOrNotNull},");
            }
        }
        {
            var fieldInPrimaryKey = string.Join(
                ", ",
                tableInfomation.ListInPrimaryKey
                    .Select(column => $"[{column.Name}]"));
            result
                .AppendLine($"  PRIMARY KEY ({fieldInPrimaryKey})")
                ;
        }
        {
            result.AppendLine(");");
        }
    }
}