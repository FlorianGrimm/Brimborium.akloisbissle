namespace Brimborium.Akloisbissle.SQLTest;

public partial class HeroTableDefinition : AKBSqlDefinitionCollection {

     /// <summary>
    /// Gets the a instance of the HeroTableDefinition class.
     /// </summary>
    public static HeroTableDefinition Instance { get; } = new();

     /// <summary>
    /// The order of the columns in the [dbo].[Hero] table.
     /// </summary>
    public enum ColumnOrder {
        Id,
        Name,
        Age,
        Address,
        CreatedAt,
        CreatedBy,
        ModifiedAt,
        ModifiedBy,
        EntityVersion
    }

    public readonly AKBValueUniqueIdentifier ColumnId = new("Id", (int)ColumnOrder.Id);
    public readonly AKBValueNVarChar ColumnName = new("Name", (int)ColumnOrder.Name, 200);
    public readonly AKBValueIntQ ColumnAge = new("Age", (int)ColumnOrder.Age);
    public readonly AKBValueNVarCharQ ColumnAddress = new("Address", (int)ColumnOrder.Address, -1);
    public readonly AKBValueDateTimeOffset ColumnCreatedAt = new("CreatedAt", (int)ColumnOrder.CreatedAt);
    public readonly AKBValueNVarChar ColumnCreatedBy = new("CreatedBy", (int)ColumnOrder.CreatedBy, 100);
    public readonly AKBValueDateTimeOffset ColumnModifiedAt = new("ModifiedAt", (int)ColumnOrder.ModifiedAt);
    public readonly AKBValueNVarChar ColumnModifiedBy = new("ModifiedBy", (int)ColumnOrder.ModifiedBy, 100);
    public readonly AKBValueRowVersionQ ColumnEntityVersion = new("EntityVersion", (int)ColumnOrder.EntityVersion);

    public HeroTableDefinition() : base("dbo", "Hero") {
        this.ListColumn = [
            this.ColumnId,
            this.ColumnName,
            this.ColumnAge,
            this.ColumnAddress,
            this.ColumnCreatedAt,
            this.ColumnCreatedBy,
            this.ColumnModifiedAt,
            this.ColumnModifiedBy,
            this.ColumnEntityVersion
        ];

    }
}

public partial class HeroTableDefinition {
    public async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<Brimborium.Akloisbissle.SQLTest.Hero>> ReadAsync(Microsoft.Data.SqlClient.SqlDataReader reader, global::System.Threading.CancellationToken cancellation) {
        global::System.Collections.Generic.List<Brimborium.Akloisbissle.SQLTest.Hero> result = new ();
        while (await reader.ReadAsync(cancellation).ConfigureAwait(false)) {
            await reader.IsDBNullAsync(this.ListColumn.Length - 1).ConfigureAwait(false);
            var item = new Brimborium.Akloisbissle.SQLTest.Hero(
                Id: this.ColumnId.Read(reader).Value,
                Name: this.ColumnName.Read(reader).Value,
                Age: this.ColumnAge.Read(reader).Value,
                Address: this.ColumnAddress.Read(reader).Value,
                CreatedAt: this.ColumnCreatedAt.Read(reader).Value,
                CreatedBy: this.ColumnCreatedBy.Read(reader).Value,
                ModifiedAt: this.ColumnModifiedAt.Read(reader).Value,
                ModifiedBy: this.ColumnModifiedBy.Read(reader).Value,
                EntityVersion: this.ColumnEntityVersion.Read(reader).Value
                );
            result.Add(item);
            
        }
        return result;
    }
}

public partial class HeroTableDefinition {
    public AKBListSqlDataRecord ConvertStructuredSchema(global::System.Collections.Generic.IEnumerable<Brimborium.Akloisbissle.SQLTest.Hero> listItem) {
        var listSource = this.GetStructuredSchema();
        foreach (var item in listItem) {
            listSource.NewRecord()
                .Set(this.ColumnId, item.Id)
                .Set(this.ColumnName, item.Name)
                .Set(this.ColumnAge, item.Age)
                .Set(this.ColumnAddress, item.Address)
                .Set(this.ColumnCreatedAt, item.CreatedAt)
                .Set(this.ColumnCreatedBy, item.CreatedBy)
                .Set(this.ColumnModifiedAt, item.ModifiedAt)
                .Set(this.ColumnModifiedBy, item.ModifiedBy)
                .Set(this.ColumnEntityVersion, item.EntityVersion)
                ;
        }
        return listSource;
    }
}
