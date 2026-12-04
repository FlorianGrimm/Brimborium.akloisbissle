namespace Brimborium.Akloisbissle.Services;

public sealed class AKBLoggerValueConverter {
    private static AKBLoggerValueConverter? _Instance;
    public static AKBLoggerValueConverter GetInstance() => _Instance ??= new AKBLoggerValueConverter();

    public ImmutableDictionary<Type, Func<object, string>> Converters { get; private set; } = ImmutableDictionary<Type, Func<object, string>>.Empty;

    public AKBLoggerValueConverter() {
        this.Add<bool>(static (value) => (value ? "true" : "false"));
        this.Add<int>(static (value) => value.ToString());
        this.Add<float>(static (value) => value.ToString());
        this.Add<double>(static (value) => value.ToString());
        this.Add<string>(static (value) => value.ToString());
    }

    public void Add<T>(Func<T, string> converter) {
        this.Converters = this.Converters.SetItem(typeof(T), (object value) => converter((T)value));
    }

    public string ConvertToString<T>(T value) {
        if (value is null) {
            return "null";
        } else if (this.Converters.TryGetValue(typeof(T), out var converter)) {
            return converter(value);
        } else if (value.GetType().IsAnsiClass && ((object)value is ICollection collection)) {
            return $"#{collection.Count}";
        } else {
            return value.GetType().FullName ?? string.Empty;
        }
    }
}