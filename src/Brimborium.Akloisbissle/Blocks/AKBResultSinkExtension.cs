namespace Brimborium.Akloisbissle.Blocks;

public static class AKBResultSinkExtension {
    extension(AKBCollectionDisposable collectionDisposable) {
        public AKBCollectionDisposable ConnectTo<T>(IAKBResultSink<T> sink, IAKBParameterSource<T> nextSource) {
            var disposable = sink.ConnectTo(nextSource);
            collectionDisposable.Add(disposable);
            return collectionDisposable;
        }
    }
    extension<T>(IAKBResultSink<T> sink) {
        public IDisposable ConnectTo(IAKBParameterSource<T> nextSource, AKBCollectionDisposable collectionDisposable) {
            var disposable = sink.ConnectTo(nextSource);
            collectionDisposable.Add(disposable);
            return disposable;
        }

        public IAKBResultSink<TOut> Translate<TOut>(
            Func<T /*value*/, IAKBResultSinkNext<TOut> /*nextSource*/, AKBExecutionContext /* executionContext */, CancellationToken /* cancellation */, Task> translateValue,
            Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateError,
            Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateDone,
            string name,
            AKBCollectionDisposable collectionDisposable) {
            var akbTranslate = new AKBTranslate<T, TOut>(
                translateValue,
                translateError,
                translateDone,
                name);
            sink.ConnectTo(akbTranslate, collectionDisposable);
            return akbTranslate;
        }

        public void Translate<TOut>(
            IAKBParameterSource<TOut> nextSource, 
            Func<T /*value*/, IAKBResultSinkNext<TOut> /*nextSource*/, AKBExecutionContext /* executionContext */, CancellationToken /* cancellation */, Task> translateValue,
            Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateError,
            Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateDone,
            string name,
            AKBCollectionDisposable collectionDisposable) {
            var akbTranslate = new AKBTranslate<T, TOut>(
                translateValue,
                translateError,
                translateDone,
                name);
            sink.ConnectTo(akbTranslate, collectionDisposable);
            akbTranslate.ConnectTo(nextSource, collectionDisposable);
        }
    }
}
