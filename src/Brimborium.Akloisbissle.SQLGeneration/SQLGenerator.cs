using Microsoft.SqlServer.Management.Smo;

using System.Text;

namespace Brimborium.Akloisbissle.SQLGeneration;

public static class SQLGenerator {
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

    public static void GetSQLEnsureProcedure(
        string name,
        bool addGO,
        StringBuilder result) {
        result.AppendLine(
            $"""
            IF (OBJECT_ID('{name}') IS NULL) BEGIN
                PRINT 'CREATE PROCEDURE {name}';
                EXEC (N'CREATE PROCEDURE {name} AS BEGIN SET NOCOUNT ON; END;');
            END ELSE BEGIN
                PRINT 'EXISTS PROCEDURE {name}';
            END;
            """)
            ;
        if (addGO) {
            result.AppendLine($"GO");
        }
    }

    public static void GetSQLProcedureMerge(
        TableInfomation tableInfomation,
        string name,
        string tvpname,
        string filterName,
        List<MapColumn> listMapColumn,
        bool addGO,
        StringBuilder result
        ) {
        var filter = tableInfomation.ListPKAndData.Single(c => c.Name == filterName);
        List<MapColumnResolved> listMapColumnResolved = new(listMapColumn.Count);
        Dictionary<string, MapColumnResolved> mapPKAndDataResolved = new(tableInfomation.ListPKAndData.Count);
        {
            Dictionary<string, Column> mapPKAndData = new(tableInfomation.ListPKAndData.Count);
            foreach (var column in tableInfomation.ListPKAndData) {
                mapPKAndData.Add(column.Name, column);
            }
            foreach (var mapColumn in listMapColumn) {
                if (mapPKAndData.TryGetValue(mapColumn.DstColumnName, out var dstColumn)) {
                    var mapColumnResolved = new MapColumnResolved(
                        mapColumn.SrcColumnName,
                        mapColumn.SrcColumnExpressionInsert,
                        mapColumn.SrcColumnExpressionUpdate,
                        mapColumn.DstColumnName,
                        dstColumn
                    );
                    listMapColumnResolved.Add(mapColumnResolved);
                    mapPKAndDataResolved.Add(mapColumn.DstColumnName, mapColumnResolved);
                } else {
                    throw new IndexOutOfRangeException($"Column {mapColumn.DstColumnName} not found in table {tableInfomation.QName}");
                }
            }
        }
        var filterDataTypeSql = filter.DataType.ConvertToSQL();
        result
            .AppendLine($"ALTER PROCEDURE {name}")
            .AppendLine($"(")
            .AppendLine($"    @source {tvpname} readonly,")
            .AppendLine($"    @filter {filterDataTypeSql}")
            .AppendLine($")")
            .AppendLine($"AS BEGIN")
            .AppendLine($"  SET NOCOUNT ON;")
            ;
        result.AppendLine($"  WITH cteDst as (");
        result.AppendLine($"    SELECT ");
        for (int i = 0; i < tableInfomation.ListPKAndData.Count; i++) {
            var column = tableInfomation.ListPKAndData[i];
            if (i == 0) {
                result.AppendLine($"        [{column.Name}]");
            } else {
                result.AppendLine($"      , [{column.Name}]");
            }
        }
        result.AppendLine($"      FROM [dbo].[Hero]");
        result.AppendLine($"      WHERE [{filter.Name}] = @filter");
        result.AppendLine($"  )");
        result.AppendLine($"  MERGE");
        result.AppendLine($"    INTO cteDst as dst");
        result.AppendLine($"    USING @source as src");
        for (int i = 0; i < tableInfomation.ListInPrimaryKey.Count; i++) {
            var column = tableInfomation.ListInPrimaryKey[i];
            if (i == 0) {
                result.Append($"    ON  ");
            } else {
                result.Append($"    AND ");
            }
            result.AppendLine($"(src.[{column.Name}] = dst.[{column.Name}])");
        }

        result.AppendLine($"");
        result.AppendLine($"    WHEN MATCHED AND (");
        for (int i = 0; i < tableInfomation.ListData.Count; i++) {
            var column = tableInfomation.ListData[i];
            if (i <= 0) {
                result.Append("              ");
            } else {
                result.Append("           OR ");
            }
            result.AppendLine($"ISNULL(NULLIF(dst.[{column.Name}], src.[{column.Name}]),NULLIF(src.[{column.Name}], dst.[{column.Name}])) IS NOT NULL");
        }
        result.AppendLine($"        )");
        result.AppendLine($"        THEN UPDATE SET");
        for (int i = 0; i < tableInfomation.ListData.Count; i++) {
            if (0 == i) {
                result.Append("            ");
            } else {
                result.Append("          , ");
            }
            var column = tableInfomation.ListData[i];
            result.AppendLine($"dst.[{column.Name}] = src.[{column.Name}]");
        }

        result.AppendLine($"");
        result.AppendLine($"    WHEN NOT MATCHED BY TARGET");
        result.AppendLine($"        THEN  INSERT (");
        for (int i = 0; i < tableInfomation.ListPKAndData.Count; i++) {
            var column = tableInfomation.ListPKAndData[i];
            if (0 == i) {
                result.Append("           ");
            } else {
                result.Append("         , ");
            }
            result.AppendLine($"[{column.Name}]");
        }
        result.AppendLine($"        )");
        result.AppendLine($"        VALUES (");
        for (int i = 0; i < tableInfomation.ListPKAndData.Count; i++) {
            var column = tableInfomation.ListPKAndData[i];
            if (0 == i) {
                result.Append("           ");
            } else {
                result.Append("         , ");
            }
            result.AppendLine($"src.[{column.Name}]");
        }
        result.AppendLine($"        )");
        result.AppendLine($"");
        result.AppendLine($"    WHEN NOT MATCHED BY SOURCE");
        result.AppendLine($"        THEN DELETE");

        result.AppendLine($"    ;");
        result.AppendLine($"");
        result
            .AppendLine($"END;")
            ;

        if (addGO) {
            result.AppendLine($"GO");
        }
    }
}

public record MapColumn(
    string SrcColumnName,
    string SrcColumnExpressionInsert,
    string SrcColumnExpressionUpdate,
    string DstColumnName
    ) {
    public static MapColumn CreateSameName(string name) {
        return new MapColumn(name, string.Empty, string.Empty, name);
    }
    public static MapColumn Create2Field(string srcColumnName, string dstColumnName) {
        return new MapColumn(srcColumnName, string.Empty, string.Empty, dstColumnName);
    }
    public static MapColumn CreateExpression(string srcColumnExpression, string dstColumnName) {
        return new MapColumn(
            string.Empty,
            srcColumnExpression,
            srcColumnExpression,
            dstColumnName);
    }
    public static MapColumn CreateExpression(string srcColumnExpressionInsert, string srcColumnExpressionUpdate, string dstColumnName) {
        return new MapColumn(
            string.Empty,
            srcColumnExpressionInsert,
            string.IsNullOrEmpty(srcColumnExpressionUpdate) ? srcColumnExpressionInsert : srcColumnExpressionUpdate,
            dstColumnName);
    }
}

public record MapColumnResolved(
    string SrcColumnName,
    string SrcColumnExpressionInsert,
    string SrcColumnExpressionUpdate,
    string DstColumnName,
    Column DstColumn
    ) {
}