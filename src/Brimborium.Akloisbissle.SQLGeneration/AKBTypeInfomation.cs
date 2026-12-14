namespace Brimborium.Akloisbissle.SQLGeneration;

public interface IAKBTypeInfomation {
    AKBCSharpName Name { get; }
    bool IsValueType { get; }
    IAKBTypeInfomation? BaseClass { get; }
}

public record AKBNativeTypeInfomation(
    AKBCSharpName Name,
    bool IsValueType,
    string[]? ExtraConstructorArguments = null
) : IAKBTypeInfomation {
    public AKBNativeTypeInfomation(
        string FullName,
        bool IsValueType,
        string[]? ExtraConstructorArguments=null
        ) : this(
            AKBCSharpName.Create(
                namespaceName: string.Empty,
                name: FullName
                ),
            IsValueType,
            ExtraConstructorArguments
            ) {
    }

    public IAKBTypeInfomation? BaseClass => null;
}


public record AKBCSharpClassInfomation(
    AKBCSharpName Name,
    List<AKBCSharpPropertyInfomation> ListProperty
) : IAKBTypeInfomation {

    public bool IsValueType => false;

    public IAKBTypeInfomation? BaseClass { get; set; }
}

public record AKBCSharpPropertyInfomation(
    string PropertyName,
    IAKBTypeInfomation PropertyType,
    AKBNameTypeInformation SQLMember
);

