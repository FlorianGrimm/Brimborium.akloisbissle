namespace Brimborium.Akloisbissle.Blocks;

/// <summary>
/// Joins input values with lookup values by key and routes each matched item to success or unmatched items to failure.
/// </summary>
/// <typeparam name="TKey">The key type used to match input values with lookup values.</typeparam>
/// <typeparam name="TIn">The input value type.</typeparam>
/// <typeparam name="TOut">The successful output value type.</typeparam>
/// <typeparam name="TLookup">The lookup value type.</typeparam>
public sealed class AKBLookupWithoutOrder<TKey, TIn, TOut, TLookup>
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
    private readonly System.Collections.Concurrent.ConcurrentDictionary<
        TKey,
        System.Collections.Concurrent.ConcurrentQueue<AKBLookupItem<TIn>>
        > _DictQueue = new();

    private readonly AKBLookupConcurrentDictionary<TKey, TLookup> _Lookup = new();

    public AKBParameterSource<TIn> SourceItem => this._SourceItem;

    public AKBParameterSource<TLookup> SourceLookup => this._SourceLookup;

    public AKBResultSink<TOut> NextSuccess => this._NextSuccess;

    public AKBResultSink<TIn> NextFailed => this._NextFailed;

    public AKBLookupWithoutOrder(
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
        var keyLookup = this._GetLookupKey(itemLookup);
        if (this._Lookup.TryAdd(keyLookup, itemLookup)) {
            // OK
            if (this._DictQueue.TryGetValue(keyLookup, out var queue)) {
                while (queue.TryDequeue(out var lookupItemIn)) {
                    await this._Map(
                        lookupItemIn.Value, itemLookup,
                        this._NextSuccess, this._NextFailed,
                        lookupItemIn.ExecutionContext, lookupItemIn.Cancellation).ConfigureAwait(false);
                }
            }
        } else {
            throw new ArgumentException($"Duplicate key {keyLookup} for lookup value {itemLookup}");
        }
    }

    private async Task onLookupError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextSuccess.NextError(exception, executionContext, cancellation).ConfigureAwait(false);
    }

    private async Task onLookupDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._InnerQueue.ProcessDone(force, executionContext, cancellation).ConfigureAwait(false);
    }

    private async Task onItemValue(TIn itemIn, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var key = this._GetItemKey(itemIn);
        if (this._Lookup.TryGetValue(key, out var itemLookup)) {
            await this._Map(
                itemIn, itemLookup,
                this._NextSuccess, this._InnerQueue,
                executionContext, cancellation).ConfigureAwait(false);
        } else {
            // retry later if lookup is done
            this._DictQueue
                .GetOrAdd(key, static (_) => new())
                .Enqueue(new(itemIn, executionContext, cancellation));
        }
    }

    private async Task onItemError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation) {
        await this._NextSuccess.NextError(exception, executionContext, cancellation);
    }

    private async Task onItemDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        if (this._SourceLookup.GetIsDone()) {
            await this._InnerQueue.ProcessDone(force, executionContext, cancellation).ConfigureAwait(false);
        }
    }

    private Task onQueueValue(TIn itemQueue, AKBExecutionContext executionContext, CancellationToken cancellation) {
        var key = this._GetItemKey(itemQueue);
        this._DictQueue.GetOrAdd(key, static (_) => new())
            .Enqueue(new(itemQueue, executionContext, cancellation));
        return Task.CompletedTask;
    }

    private Task onQueueError(Exception exception, AKBExecutionContext executionContext, CancellationToken cancellation)
        => this._NextSuccess.NextError(exception, executionContext, cancellation);

    private async Task onQueueDone(bool force, AKBExecutionContext executionContext, CancellationToken cancellation) {
        foreach(var kvp in this._DictQueue) {
            this._DictQueue.Remove(kvp.Key, out _);
            var key = kvp.Key;
            var queue = kvp.Value;
            if (this._Lookup.TryGetValue(key, out var itemLookup)) {
                while (queue.TryDequeue(out var lookupItemIn)) {
                    await this._Map(
                        lookupItemIn.Value, itemLookup,
                        this._NextSuccess,
                        this._NextFailed,
                        lookupItemIn.ExecutionContext,
                        lookupItemIn.Cancellation).ConfigureAwait(false);
                }
            } else {
                while (queue.TryDequeue(out var lookupItemIn)) {
                    await this._NextFailed.NextValue(lookupItemIn.Value, lookupItemIn.ExecutionContext, lookupItemIn.Cancellation).ConfigureAwait(false);
                }
            }
        }

        if (this._SourceItem.GetIsDone()) {
            await this._NextSuccess.NextDone(force: false, executionContext, cancellation).ConfigureAwait(false);
            await this._NextFailed.NextDone(force: false, executionContext, cancellation).ConfigureAwait(false);
        }
    }
}
