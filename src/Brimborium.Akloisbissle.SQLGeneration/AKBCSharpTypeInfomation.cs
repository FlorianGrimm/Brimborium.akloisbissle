namespace Brimborium.Akloisbissle.SQLGeneration;

public interface IAKBCSharpTypeInfomation {
    AKBCSharpName Name { get; }
    bool IsValueType { get; }
    IAKBCSharpTypeInfomation? BaseClass { get; }
}

public record AKBCSharpNativeTypeInfomation(
    AKBCSharpName Name,
    bool IsValueType,
    string[]? ExtraConstructorArguments = null
) : IAKBCSharpTypeInfomation {
    public AKBCSharpNativeTypeInfomation(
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

    public IAKBCSharpTypeInfomation? BaseClass => null;
}


public record AKBCSharpClassInfomation(
    AKBCSharpName Name,
    List<AKBCSharpPropertyInfomation> ListProperty
) : IAKBCSharpTypeInfomation {

    public bool IsValueType => false;

    public IAKBCSharpTypeInfomation? BaseClass { get; set; }
}

public record AKBCSharpPropertyInfomation(
    string PropertyName,
    IAKBCSharpTypeInfomation PropertyType,
    AKBNameTypeInformation SQLMember
);

