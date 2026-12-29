namespace Brimborium.Akloisbissle.Fluss;

/// <summary>
/// Converts values to strings for AKB logging and supports custom converters for specific types.
/// </summary>
/// <remarks>
/// The converter provides default formatting for <see cref="bool"/>, <see cref="int"/>,
/// <see cref="float"/>, <see cref="double"/>, and <see cref="string"/> values.
/// Custom converters can be registered with <see cref="Add{T}(Func{T, string})"/>.
/// </remarks>
public sealed class AKBFlussLoggerValueConverter {
    private static AKBFlussLoggerValueConverter? _Instance;

    /// <summary>
    /// Gets the shared converter instance.
    /// </summary>
    /// <returns>The shared <see cref="AKBFlussLoggerValueConverter"/> instance.</returns>
    public static AKBFlussLoggerValueConverter GetInstance() => _Instance ??= new AKBFlussLoggerValueConverter();

    /// <summary>
    /// Gets the registered value converters keyed by their target <see cref="Type"/>.
    /// </summary>
    public ImmutableDictionary<Type, Func<object, string>> Converters { get; private set; } =
        ImmutableDictionary<Type, Func<object, string>>.Empty;

    /// <summary>
    /// Initializes a new converter instance with the built-in type converters.
    /// </summary>
    public AKBFlussLoggerValueConverter() {
        this.Add<bool>(static (value) => value ? "true" : "false");
        this.Add<int>(static (value) => value.ToString());
        this.Add<float>(static (value) => value.ToString());
        this.Add<double>(static (value) => value.ToString());
        this.Add<string>(static (value) => value.ToString());
    }

    /// <summary>
    /// Registers or replaces the converter for a specified type.
    /// </summary>
    /// <typeparam name="T">The type handled by the converter.</typeparam>
    /// <param name="converter">The function that converts a value of type <typeparamref name="T"/> to a string.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="converter"/> is <see langword="null"/>.
    /// </exception>
    public void Add<T>(Func<T, string> converter) {
        this.Converters = this.Converters.SetItem(typeof(T), (object value) => converter((T)value));
    }

    /// <summary>
    /// Converts a value to its string representation used for logging.
    /// </summary>
    /// <typeparam name="T">The type of the value to convert.</typeparam>
    /// <param name="value">The value to convert.</param>
    /// <returns>
    /// <c>"null"</c> for a null value, the converter result for a registered type,
    /// a collection's item count prefixed by <c>#</c>, or the runtime type name.
    /// </returns>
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