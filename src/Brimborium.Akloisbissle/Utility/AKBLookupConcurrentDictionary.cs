namespace Brimborium.Akloisbissle.Utility; 

public sealed class AKBLookupConcurrentDictionary<TKey, TValue>
    where TKey : notnull {

    private readonly ConcurrentDictionary<TKey, TValue> _DictLookup;

    public AKBLookupConcurrentDictionary() {
        this._DictLookup = new ConcurrentDictionary<TKey, TValue>();
    }

    public AKBLookupConcurrentDictionary(ConcurrentDictionary<TKey, TValue> dictLookup) {
        this._DictLookup = dictLookup;
    }

    public ConcurrentDictionary<TKey, TValue> DictLookup => this._DictLookup;

    public bool TryAdd(TKey key, TValue value) => this._DictLookup.TryAdd(key, value);

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) => this._DictLookup.TryGetValue(key, out value);
    public bool ContainsKey(TKey key) => this._DictLookup.ContainsKey(key);
}

public static class AKBLookupConcurrentDictionaryExtension {
    extension<TKey, TValue>(AKBLookupConcurrentDictionary<TKey, TValue> lookupDirectory) where TKey : notnull {
        public bool TryLookupAndMap<TSrc, TDst>(
            TSrc src,
            Func<TSrc, TKey> getSourceKey,
            Func<TSrc, TValue, TDst> map,
            [MaybeNullWhen(false)] out TDst dst) {
            TKey key = getSourceKey(src);
            if (lookupDirectory.TryGetValue(key, out var value)) {
                dst = map(src, value);
                return true;
            } else {
                dst = default;
                return false;
            }
        }

        public (List<TDst> listSuccess, List<TSrc> listFailed) TryLookupAndMap<TSrc, TDst>(
            List<TSrc> listSrc,
            Func<TSrc, TKey> getSourceKey,
            Func<TSrc, TValue, TDst> map) {
            var listSuccess = new List<TDst>();
            var listFailed = new List<TSrc>();
            foreach (var itemSrc in listSrc) {
                TKey key = getSourceKey(itemSrc);
                if (lookupDirectory.TryGetValue(key, out var value)) {
                    var dst = map(itemSrc, value);
                    listSuccess.Add(dst);
                } else {
                    listFailed.Add(itemSrc);
                }
            }
            return (listSuccess, listFailed);
        }
    }
}
