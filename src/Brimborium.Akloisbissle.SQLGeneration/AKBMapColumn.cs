namespace Brimborium.Akloisbissle.SQLGeneration;

public record AKBMapColumn(
    string SrcColumnName,
    string SrcColumnExpressionInsert,
    string SrcColumnExpressionUpdate,
    string DstColumnName
    ) {
    public static AKBMapColumn CreateSameName(string name) {
        return new AKBMapColumn(name, string.Empty, string.Empty, name);
    }
    public static AKBMapColumn Create2Field(string srcColumnName, string dstColumnName) {
        return new AKBMapColumn(srcColumnName, string.Empty, string.Empty, dstColumnName);
    }
    public static AKBMapColumn CreateExpression(string srcColumnExpression, string dstColumnName) {
        return new AKBMapColumn(
            string.Empty,
            srcColumnExpression,
            srcColumnExpression,
            dstColumnName);
    }
    public static AKBMapColumn CreateExpression(string srcColumnExpressionInsert, string srcColumnExpressionUpdate, string dstColumnName) {
        return new AKBMapColumn(
            string.Empty,
            srcColumnExpressionInsert,
            string.IsNullOrEmpty(srcColumnExpressionUpdate) ? srcColumnExpressionInsert : srcColumnExpressionUpdate,
            dstColumnName);
    }
}
