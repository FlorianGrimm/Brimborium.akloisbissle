namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class AKBSqlGenerator {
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
}