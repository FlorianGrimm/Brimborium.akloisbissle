namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class SQLGenerator {
    public static void GetSQLCreateTypeTable(
        TableInfomation tableInfomation,
        string tvpName,
        StringBuilder result
        ) {
        {
            result
                .AppendLine($"CREATE TYPE {tvpName} AS TABLE")
                .AppendLine("(");
        }
        {
            foreach (var column in tableInfomation.ListPKAndData) {
                var sqlDataType = column.DataType.ConvertToSQL();
                var nullSQL = column.Nullable ? "NULL" : "NOT NULL";
                result.AppendLine($"  [{column.Name}] {sqlDataType} {nullSQL},");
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