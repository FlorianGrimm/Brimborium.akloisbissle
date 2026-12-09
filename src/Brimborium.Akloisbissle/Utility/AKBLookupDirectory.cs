namespace Brimborium.Akloisbissle.Utility;

public sealed class AKBLookupDirectory<TKey, TValue>
    where TKey : notnull {
    
    private readonly Dictionary<TKey, TValue> _DictLookup;

    public AKBLookupDirectory() {
        this._DictLookup = new Dictionary<TKey, TValue>();
    }

    public AKBLookupDirectory(Dictionary<TKey, TValue> dictLookup) {
        this._DictLookup = dictLookup;
    }

    public Dictionary<TKey, TValue> DictLookup => this._DictLookup;

    public bool TryAdd(TKey key, TValue value) => this._DictLookup.TryAdd(key, value);

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) => this._DictLookup.TryGetValue(key, out value);
}

public static class AKBLookupDirectoryExtension {
    extension<TKey, TValue>(AKBLookupDirectory<TKey, TValue> lookupDirectory) where TKey : notnull {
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
