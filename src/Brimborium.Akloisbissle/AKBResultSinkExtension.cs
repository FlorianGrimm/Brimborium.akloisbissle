namespace Brimborium.Akloisbissle;

public static class AKBResultSinkExtension {
    extension<T>(IAKBResultSink<T> sink) {
        public IDisposable ConnectTo(IAKBParameterSource<T> nextSource, AKBCollectionDisposable collectionDisposable) {
            var disposable = sink.ConnectTo(nextSource);
            collectionDisposable.Add(disposable);
            return disposable;
        }

        public void Translate<TOut>(
            IAKBParameterSource<TOut> nextSource, 
            Func<T /*value*/, IAKBParameterSource<TOut> /*nextSource*/, IAKBExecutionContext /* executionContext */, CancellationToken /* cancellation */, Task> translate,
            AKBCollectionDisposable collectionDisposable) {
            var akbTranslate = new AKBTranslate<T, TOut>(nextSource, translate);
            sink.ConnectTo(akbTranslate.ParameterSource, collectionDisposable);
            akbTranslate.ResultSink.ConnectTo(nextSource, collectionDisposable);
        }
    }
}
