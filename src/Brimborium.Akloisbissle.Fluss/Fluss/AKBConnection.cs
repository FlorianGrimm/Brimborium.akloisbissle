namespace Brimborium.Akloisbissle.Fluss;

public sealed record AKBConnection<TSource, TTarget>(
        IAKBFlussProcess<TSource> Source,
        IAKBFlussProcess<TTarget> Target)
    : IAKBConnection<TSource, TTarget>
    //, IAKBConnection
    {
    public IAKBFlussProcess<TSource> GetSource() => this.Source;

    public IAKBFlussProcess<TTarget> GetTarget() => this.Target;
}
