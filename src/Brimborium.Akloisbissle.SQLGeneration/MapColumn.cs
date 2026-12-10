namespace Brimborium.Akloisbissle.SQLGeneration;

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
