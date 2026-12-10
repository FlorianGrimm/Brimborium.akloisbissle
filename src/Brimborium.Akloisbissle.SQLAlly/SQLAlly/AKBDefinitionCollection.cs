namespace Brimborium.Akloisbissle.SQLAlly;

public class AKBSqlDefinitionCollection {
    public AKBSqlDefinitionCollection(
        string schemaName,
        string tableName
        ) {
        this.SchemaName = schemaName;
        this.TableName = tableName;
    }

    public string SchemaName { get; }
    public string TableName { get; }
    public AKBValueDefinition[] ListColumn { get; set; } = [];
    public Microsoft.Data.SqlClient.Server.SqlMetaData[] GetStructuredSchema() {
        Microsoft.Data.SqlClient.Server.SqlMetaData[]  result = new Microsoft.Data.SqlClient.Server.SqlMetaData[this.ListColumn.Length];
        for (int i = 0; i < this.ListColumn.Length; i++) {
            var column = this.ListColumn[i];
            result[i] = new Microsoft.Data.SqlClient.Server.SqlMetaData(column.Name, column.DbType);
        }
        return result;
    }
}
