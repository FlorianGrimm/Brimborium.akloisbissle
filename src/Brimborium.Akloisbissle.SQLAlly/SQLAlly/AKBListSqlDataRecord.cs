namespace Brimborium.Akloisbissle.SQLAlly;

/// <summary>
/// Represents a collection of SQL data records that share a schema.
/// </summary>
/// <remarks>The schema defines the columns for each record, and the collection stores the records.</remarks>
public sealed class AKBListSqlDataRecord {
    public AKBListSqlDataRecord(
        Microsoft.Data.SqlClient.Server.SqlMetaData[] schema
        ) {
        this.Schema = schema;
    }

    /// <summary>
    /// Gets the metadata schema for the record.
    /// </summary>
    public SqlMetaData[] Schema { get; }

    /// <summary>
    /// Gets the SQL data records.
    /// </summary>
    public List<SqlDataRecord> ListRecord { get; } = new List<SqlDataRecord>();

    /// <summary>
    /// Creates a new SQL data record using the configured schema and adds it to the record list.
    /// </summary>
    /// <returns>The newly created SQL data record.</returns>
    public SqlDataRecord NewRecord() {
        SqlDataRecord result = new(this.Schema);
        this.ListRecord.Add(result);
        return result;
    }
}