namespace Brimborium.Akloisbissle;

public class AKBTranslate<TIn, TOut>  {
    private IAKBParameterSource<TIn> _ParameterSource;
    private IAKBResultSink<TOut> _ResultSink;
    public AKBTranslate(
        IAKBParameterSource<TOut> nextSource, 
        Func<TIn, IAKBParameterSource<TOut>, IAKBExecutionContext, CancellationToken, Task> translate
        ) {
        
    }

    public IAKBParameterSource<TIn> ParameterSource => this._ParameterSource; 
    public IAKBResultSink<TOut> ResultSink => this._ResultSink; 
}