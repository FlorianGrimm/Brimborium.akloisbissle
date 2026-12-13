namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBSqlGenerator {
    public static void GetSQLProcedureMergeChanges(
        MergeInfomation mergeInfomation,
        string name,
        string tvpname,
        string tableDataChange,
        bool addGO,
        StringBuilder result
    ) {
        var filter = mergeInfomation.FilterColumn;
        var listMapColumn = mergeInfomation.ListMapColumn;
        var filterDataTypeSql = filter?.DstColumn.ConvertToSQL();
        result
            .AppendLine($"ALTER PROCEDURE {name}")
            .AppendLine($"(");

        result.AppendLinesJoin(
            [
                $"    @source {tvpname} readonly",
                ((filterDataTypeSql is null)?"":$"    @filter {filterDataTypeSql}")
            ]);
        result
            .AppendLine($")")
            .AppendLine($"AS BEGIN")
            .AppendLine($"  SET NOCOUNT ON;")
            .AppendLine($"")

            .AppendLine($"DECLARE @DataChangeTime DATETIME2 = getdate();")
            .AppendLine($"")

            .AppendLine($"  WITH cteDst as (")
            .AppendLine($"    SELECT ")
            .AppendLinesJoin(
                mergeInfomation.ListPKAndData.Select(c => c.QDstColumnName),
                join: ",",
                prefix: "      ",
                suffix: ""
            )
            .AppendLine($"      FROM [dbo].[Hero]")
            .AppendLineNotNull(
                filter,
                (filter) => $"      WHERE ({filter.QDstColumnName} = @filter)")
            .AppendLine($"  )")

            .AppendLine($"  INSERT INTO {tableDataChange}")
            .AppendLine($"  (")
            .AppendLine($"      [DataChangeTime],")
            .AppendLine($"      [DataChangeAction],")
            .AppendLinesJoin(
               mergeInfomation.ListPKAndData.Select(c => c.QDstColumnName),
                join: ",",
                prefix: "      ",
                suffix: ""
            )
            .AppendLine($"  )")
            .AppendLine($"  SELECT")
            .AppendLine($"      @DataChangeTime,")
            .AppendLine($"      [DataChangeAction],")
            .AppendLinesJoin(
               mergeInfomation.ListPKAndData.Select(c => c.QDstColumnName),
                join: ",",
                prefix: "      ",
                suffix: ""
            )
            .AppendLine($"  FROM (")

            .AppendLine($"  MERGE")
            .AppendLine($"    INTO cteDst as dst")
            .AppendLine($"    USING @source as src")
            .AppendLinesJoin(
                mergeInfomation.ListInPrimaryKey
                    .Select(column => $"(src.{column.QDstColumnName} = dst.{column.QDstColumnName})"),
                join: "",
                prefix: "    ",
                prefixFirst: "ON  ",
                prefixMiddle: "AND ",
                prefixLast: "AND ",
                suffix: "")

            .AppendLine($"")

            .AppendLine($"    WHEN MATCHED AND (")
            .AppendLinesJoin(
                mergeInfomation.ListData
                .Select(column =>
                    $"ISNULL(NULLIF(dst.{column.QDstColumnName}, src.{column.QDstColumnName}),NULLIF(src.{column.QDstColumnName}, dst.{column.QDstColumnName})) IS NOT NULL"),
                join: "",
                prefix: "           ",
                prefixFirst: "    ",
                prefixMiddle: "OR  ",
                prefixLast: "OR  ",
                suffix: "")
            .AppendLine($"        )")
            .AppendLine($"        THEN UPDATE SET")
            .AppendLinesJoin(
                mergeInfomation.ListData
                .Select(column =>
                    $"dst.{column.QDstColumnName} = src.{column.QDstColumnName}"),
                join: ",",
                prefix: "            ")

            .AppendLine($"")

            .AppendLine($"    WHEN NOT MATCHED BY TARGET")
            .AppendLine($"        THEN  INSERT (")
            .AppendLinesJoin(
                mergeInfomation.ListPKAndData
                    .Select(column => column.QDstColumnName),
                join: ",",
                prefix: "            "
            )
            .AppendLine($"        )")
            .AppendLine($"        VALUES (")
            .AppendLinesJoin(
                mergeInfomation.ListPKAndData
                    .Select(column => $"src.{column.QDstColumnName}"),
                join: ",",
                prefix: "            "
            )
            .AppendLine($"        )")

            .AppendLine($"")

            .AppendLine($"    WHEN NOT MATCHED BY SOURCE")
            .AppendLine($"        THEN DELETE")

            .AppendLine($"")
            .AppendLine($"    OUTPUT")
            .AppendLine($"        $action AS [Action],")
            .AppendLinesJoin(
                mergeInfomation.ListPKAndData
                    .Select(column => $"CASE WHEN $action='DELETE' THEN Deleted.{column.QDstColumnName} ELSE Inserted.{column.QDstColumnName} END AS {column.QDstColumnName}"),
                join: ",",
                prefix: "        "
            )
            .AppendLine($"    ) AS Changes (")
            .AppendLine($"        [Action],")
            .AppendLinesJoin(
                mergeInfomation.ListPKAndData
                    .Select(column => column.QDstColumnName),
                join: ",",
                prefix: "        "
            )
            .AppendLine($"    )")
            .AppendLine($"    ;")
            .AppendLine($"")
            .AppendLine($"END;")
            ;
        if (addGO) {
            result.AppendLine($"GO");
        }
    }

}
