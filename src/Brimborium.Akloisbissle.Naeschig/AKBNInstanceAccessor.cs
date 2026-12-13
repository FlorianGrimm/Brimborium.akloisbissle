namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNInstanceAccessor { 
}

public class AKBNInstanceAccessor<T> : AKBNInstanceAccessor {
    public List<AKBNParameter> GetParameters(
        T instance
        ) {
        List<AKBNParameter> listParameter = new();
        return this.GetParameters(instance, listParameter);
    }

    /// <summary>
    /// Gets the parameters exposed by public instance properties of the specified instance.
    /// </summary>
    /// <param name="instance">The instance whose properties are inspected.</param>
    /// <param name="listParameter">The list to append parameters to, or <c>null</c> to create a new list.</param>
    /// <returns>The list containing the parameters found.</returns>
    /// <remarks>This uses reflection to inspect the public instance properties of the specified instance. override to better performance.</remarks>
    public virtual List<AKBNParameter> GetParameters(
        T instance,
        List<AKBNParameter> listParameter
        ) {
        var properties = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        foreach (var property in properties) {
            if (property.CanRead
                && typeof(AKBNParameter).IsAssignableFrom(property.PropertyType)) {
                if (property.GetValue(instance) is AKBNParameter parameter) { 
                    listParameter.Add(parameter);
                }
            }
        }

        return listParameter;
    }
}
