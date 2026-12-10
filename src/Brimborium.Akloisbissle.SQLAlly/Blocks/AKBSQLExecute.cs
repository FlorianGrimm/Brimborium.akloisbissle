namespace Brimborium.Akloisbissle.Blocks;

public class AKBSQLExecute<TIn, TOut>
    : AKBBaseSourceSinkNext<TIn, TOut> {
    public AKBSQLExecute(
        string connectionString,
        string name,
        AKBBaseOptions? options = default
        ) : base(name, options) {
        this.ConnectionString = connectionString;
    }

    public string ConnectionString { get; set; }

    protected override Task ProcessValueInner(TIn value, AKBExecutionContext executionContext, CancellationToken cancellation) {
        throw new NotImplementedException();
    }
}
