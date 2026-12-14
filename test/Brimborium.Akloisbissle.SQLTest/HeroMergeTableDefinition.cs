namespace Brimborium.Akloisbissle.SQLTest;

public partial class HeroMergeTableDefinition : AKBSqlDefinitionCollection {

     /// <summary>
    /// Gets the a instance of the HeroMergeTableDefinition class.
     /// </summary>
    public static HeroMergeTableDefinition Instance { get; } = new();

     /// <summary>
    /// The order of the columns in the [dbo].[HeroMerge] table.
     /// </summary>
    public enum ColumnOrder {
        Source,
        Filter
    }

    public readonly AKBValueNVarCharQ ColumnSource = new("@source", (int)ColumnOrder.Source, 0);
    public readonly AKBValueNVarCharQ ColumnFilter = new("@filter", (int)ColumnOrder.Filter, 200);

    public HeroMergeTableDefinition() : base("dbo", "HeroMerge") {
        this.ListColumn = [
            this.ColumnSource,
            this.ColumnFilter
        ];

    }
}

