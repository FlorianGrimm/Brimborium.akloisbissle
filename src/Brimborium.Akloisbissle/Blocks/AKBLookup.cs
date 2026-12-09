namespace Brimborium.Akloisbissle.Blocks;


public sealed class AKBLookup<TKey, TIn, TOut, TLookup>
    : AKBBaseNamedConnectionPoint
    where TKey : notnull {
    private readonly AKBParameterSource<TIn> _SourceItem;
    private readonly AKBParameterSource<TLookup> _SourceLookup;
    private readonly AKBParameterSource<TIn> _InnerQueue;

    private readonly AKBResultSink<TOut> _NextSuccess;
    private readonly AKBResultSink<TIn> _NextFailed;

    private readonly Func<TIn, TKey> _GetItemKey;
    private readonly Func<TLookup, TKey> _GetLookupKey;
    private readonly Func<TIn, TLookup, IAKBNextBlock<TOut> /*success*/, IAKBNextBlock<TIn> /*fail*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation */, Task> _Map;

    private readonly System.Collections.Concurrent.ConcurrentQueue<AKBLookupItem<TIn>> _Queue = new();

    private readonly AKBLookupConcurrentDictionary<TKey, TLookup> _Lookup = new();

    public AKBParameterSource<TIn> SourceItem => this._SourceItem;

    public AKBParameterSource<TLookup> SourceLookup => this._SourceLookup;

    public AKBResultSink<TOut> NextSuccess => this._NextSuccess;

    public AKBResultSink<TIn> NextFailed => this._NextFailed;

    public AKBLookup(
        Func<TIn, TKey> getItemKey,
        Func<TLookup, TKey> getLookupKey,
        Func<TIn, TLookup, IAKBNextBlock<TOut> /*success*/, IAKBNextBlock<TIn> /*fail*/, AKBExecutionContext /*executionContext*/, CancellationToken /*cancellation */, Task> map,
        string name,
        AKBBaseOptions? options = default
        ) : base(name) {
        this._SourceItem = new(
            name: $"{name}.Item",
            onValue: this.onItemValue,
            onError: this.onItemError,
            onDone: this.onItemDone,
            options: options);
        this._SourceLookup = new(
            name: $"{name}.Lookup",
            onValue: this.onLookupValue,
            onError: this.onLookupError,
            onDone: this.onLookupDone,
            options: options);

        this._InnerQueue = new(
            $"{name}.Queue",
            onValue: this.onQueueValue,
            onError: this.onQueueError,
            onDone: this.onQueueDone,
            options: new AKBBaseOptions() { MaxDegreeOfParallelism = 0 });


        this._NextSuccess = new($"{name}.Success");
        this._NextFailed = new($"{name}.Failed");

        this._GetItemKey = getItemKey;
        this._GetLookupKey = getLookupKey;
        this._Map = map;
    }

    private async Task onLookupValue(TLookup itemLookup, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var key = this._GetLookupKey(itemLookup);
        if (this._Lookup.TryAdd(key, itemLookup)) {
            // OK
        } else {
            throw new ArgumentException($"Duplicate key {key} for lookup value {itemLookup}");
        }
    }

    private async Task onLookupError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextSuccess.NextError(exception, executionContext, cancellation).ConfigureAwait(false);
    }

    private async Task onLookupDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._InnerQueue.ProcessDone(force, executionContext, cancellation).ConfigureAwait(false);
    }

    private async Task onItemValue(TIn itemIn, AKBExecutionContext executionContext, CancellationToken cancellation) {
        /*
                var key = this._GetItemKey(itemIn);

                if (this._Lookup.TryGetValue(key, out var itemLookup)) {
                    var itemOut = this._Map(itemIn, itemLookup);
                    await this._ResultSinkNextSuccess.NextValue(itemOut, executionContext, cancellation).ConfigureAwait(false);
                } else {
                    if (this._ParameterSourceLookup.GetIsDone()) {
                        await this._ResultSinkNextFailed.NextValue(itemIn, executionContext, cancellation).ConfigureAwait(false);
                    } else {
                        this._Queue.Enqueue(new (itemIn, executionContext, cancellation));
                    }
                }
        */

        var key = this._GetItemKey(itemIn);

        if (this._Lookup.TryGetValue(key, out var itemLookup)) {
            await this._Map(
                itemIn, itemLookup,
                this._NextSuccess, this._InnerQueue,
                executionContext, cancellation).ConfigureAwait(false);
        } else {
            // keep order
            this._Queue.Enqueue(new(itemIn, executionContext, cancellation));
        }
    }

    private async Task onItemError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextSuccess.NextError(exception, executionContext, cancellation);
    }

    private async Task onItemDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._SourceLookup.GetIsDone()) {
            await this._NextSuccess.NextDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    private Task onQueueValue(TIn itemQueue, AKBExecutionContext executionContext, CancellationToken cancellation) {
        this._Queue.Enqueue(new(itemQueue, executionContext, cancellation));
        return Task.CompletedTask;
    }

    private Task onQueueError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this._NextSuccess.NextError(exception, executionContext, cancellation);

    private async Task onQueueDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        while (this._Queue.TryDequeue(out var lookupItemIn)) {
            var key = this._GetItemKey(lookupItemIn.Value);
            if (this._Lookup.TryGetValue(key, out var itemLookup)) {
                await this._Map(
                    lookupItemIn.Value, itemLookup,
                    this._NextSuccess,
                    this._NextFailed,
                    lookupItemIn.ExecutionContext,
                    lookupItemIn.Cancellation).ConfigureAwait(false);
            } else {
                await this._NextFailed.NextValue(lookupItemIn.Value, lookupItemIn.ExecutionContext, lookupItemIn.Cancellation).ConfigureAwait(false);
            }
            await this._NextFailed.NextDone(force: false, executionContext, cancellation).ConfigureAwait(false);
            if (this._SourceItem.GetIsDone()) {
                await this._NextSuccess.NextDone(force: false, executionContext, cancellation).ConfigureAwait(false);
            }
        }
    }
}

public record struct AKBLookupItem<T>(T Value, AKBExecutionContext ExecutionContext, CancellationToken Cancellation);
