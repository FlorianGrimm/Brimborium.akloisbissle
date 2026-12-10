namespace Brimborium.Akloisbissle.SQLGeneration;

public record MapColumnResolved(
    string SrcColumnName,
    string SrcColumnExpressionInsert,
    string SrcColumnExpressionUpdate,
    string DstColumnName,
    Column DstColumn
    ) {
    public string QDstColumnName => $"[{this.DstColumn.Name}]";
}