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
            string name,
            AKBCollectionDisposable collectionDisposable,
            Func<T /*value*/, IAKBResultSinkNext<TOut> /*nextSource*/, AKBExecutionContext /* executionContext */, CancellationToken /* cancellation */, Task> translateValue,
            Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateError = default,
            Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateDone = default,
            AKBBaseOptions? options = default
            ) {
            var akbTranslate = new AKBTranslate<T, TOut>(
                name,
                translateValue,
                translateError,
                translateDone,
                options);
            sink.ConnectTo(akbTranslate, collectionDisposable);
            return akbTranslate;
        }

        public void Translate<TOut>(
            string name,
            AKBCollectionDisposable collectionDisposable,
            IAKBParameterSource<TOut> nextSource,
            Func<T /*value*/, IAKBResultSinkNext<TOut> /*nextSource*/, AKBExecutionContext /* executionContext */, CancellationToken /* cancellation */, Task> translateValue,
            Func<Exception, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateError = default,
            Func<bool, IAKBResultSinkNext<TOut>, AKBExecutionContext, CancellationToken, Task>? translateDone = default,
            AKBBaseOptions? options = default) {
            var akbTranslate = new AKBTranslate<T, TOut>(
                name,
                translateValue,
                translateError,
                translateDone,
                options);
            sink.ConnectTo(akbTranslate, collectionDisposable);
            akbTranslate.ConnectTo(nextSource, collectionDisposable);
        }
    }
}
