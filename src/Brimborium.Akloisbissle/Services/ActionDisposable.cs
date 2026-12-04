namespace Brimborium.Akloisbissle.Services;

public static class ActionDisposable {
    public static ActionDisposable<V> Create<V>(V value, Action<V> action)
        => new ActionDisposable<V>(value, action);
}

public sealed class ActionDisposable<V> : IDisposable {
    private V _Value;
    private Action<V> _Action;

    public ActionDisposable(V value, Action<V> action) {
        this._Value = value;
        this._Action = action;
    }

    public void Dispose() {
        this._Action(this._Value);
        this._Action = (_Noop ??= Noop);
        this._Value = default!;
    }

    private static void Noop(V value) { }
    private static Action<V>? _Noop;
}
