namespace Brimborium.Akloisbissle.SQLAlly;

/// <summary>
/// Represents the SQL column definitions for a database table.
/// </summary>
public class AKBSqlDefinitionCollection {
    /// <summary>
    /// Initializes a new SQL definition collection with the specified schema name and name.
    /// </summary>
    /// <param name="schemaName">The schema name.</param>
    /// <param name="name">The collection name.</param>
    public AKBSqlDefinitionCollection(
        string schemaName,
        string name
        ) {
        this.SchemaName = schemaName;
        this.Name = name;
    }
    /// <summary>
    /// Gets the name of the database schema.
    /// </summary>
    public string SchemaName { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the qualified name of the object.
    /// </summary>
    public string QName => string.IsNullOrEmpty(this.SchemaName)
        ? $"[{this.Name}]"
        : $"[{this.SchemaName}].[{this.Name}]";

    /// <summary>
    /// a list of columns / parameter to read or write.
    /// </summary>
    public AKBValueDefinition[] ListColumn { get; set; } = [];

    /// <summary>
    /// Gets the structured schema for the SQL data records based on the column definitions.
    /// </summary>
    /// <returns>A new AKBListSqlDataRecord with the configured schema.</returns>
    public AKBListSqlDataRecord GetStructuredSchema() {
        Microsoft.Data.SqlClient.Server.SqlMetaData[] schema = new Microsoft.Data.SqlClient.Server.SqlMetaData[this.ListColumn.Length];
        for (int i = 0; i < this.ListColumn.Length; i++) {
            var column = this.ListColumn[i];
            schema[i] = column.CreateSqlMetaData();
            // schema[i] = new Microsoft.Data.SqlClient.Server.SqlMetaData(column.Name, column.DbType);
        }
        return new(schema);
    }
}
