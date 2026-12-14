namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class WellknownTypes {
    // Not Nullable
    public static readonly AKBCSharpNativeTypeInfomation Boolean = new AKBCSharpNativeTypeInfomation("bool", true);
    public static readonly AKBCSharpNativeTypeInfomation ByteArray = new AKBCSharpNativeTypeInfomation("byte[]", false);
    public static readonly AKBCSharpNativeTypeInfomation Decimal = new AKBCSharpNativeTypeInfomation("decimal", true);
    public static readonly AKBCSharpNativeTypeInfomation DateOnly = new AKBCSharpNativeTypeInfomation("global::System.DateOnly", true);
    public static readonly AKBCSharpNativeTypeInfomation DateTime = new AKBCSharpNativeTypeInfomation("global::System.DateTime", true);
    public static readonly AKBCSharpNativeTypeInfomation DateTimeOffset = new AKBCSharpNativeTypeInfomation("global::System.DateTimeOffset", true);
    public static readonly AKBCSharpNativeTypeInfomation Double = new AKBCSharpNativeTypeInfomation("double", true);
    public static readonly AKBCSharpNativeTypeInfomation Guid = new AKBCSharpNativeTypeInfomation("global::System.Guid", true);
    public static readonly AKBCSharpNativeTypeInfomation Float = new AKBCSharpNativeTypeInfomation("float", true);
    public static readonly AKBCSharpNativeTypeInfomation Int8 = new AKBCSharpNativeTypeInfomation("byte", true);
    public static readonly AKBCSharpNativeTypeInfomation Int16 = new AKBCSharpNativeTypeInfomation("short", true);
    public static readonly AKBCSharpNativeTypeInfomation Int32 = new AKBCSharpNativeTypeInfomation("int", true);
    public static readonly AKBCSharpNativeTypeInfomation Int64 = new AKBCSharpNativeTypeInfomation("long", true);
    public static readonly AKBCSharpNativeTypeInfomation String = new AKBCSharpNativeTypeInfomation("string", false);
}

public static partial class WellknownTypes {
    // Nullable
    public static readonly AKBCSharpNativeTypeInfomation BooleanQ = new AKBCSharpNativeTypeInfomation("bool?", true);
    public static readonly AKBCSharpNativeTypeInfomation ByteArrayQ = new AKBCSharpNativeTypeInfomation("byte[]?", false);
    public static readonly AKBCSharpNativeTypeInfomation DecimalQ = new AKBCSharpNativeTypeInfomation("decimal?", true);
    public static readonly AKBCSharpNativeTypeInfomation DateOnlyQ = new AKBCSharpNativeTypeInfomation("global::System.DateOnly?", true);
    public static readonly AKBCSharpNativeTypeInfomation DateTimeQ = new AKBCSharpNativeTypeInfomation("global::System.DateTime?", true);
    public static readonly AKBCSharpNativeTypeInfomation DateTimeOffsetQ = new AKBCSharpNativeTypeInfomation("global::System.DateTimeOffset?", true);
    public static readonly AKBCSharpNativeTypeInfomation DoubleQ = new AKBCSharpNativeTypeInfomation("double?", true);
    public static readonly AKBCSharpNativeTypeInfomation GuidQ = new AKBCSharpNativeTypeInfomation("global::System.Guid?", true);
    public static readonly AKBCSharpNativeTypeInfomation FloatQ = new AKBCSharpNativeTypeInfomation("float?", true);
    public static readonly AKBCSharpNativeTypeInfomation Int8Q = new AKBCSharpNativeTypeInfomation("byte?", true);
    public static readonly AKBCSharpNativeTypeInfomation Int16Q = new AKBCSharpNativeTypeInfomation("short?", true);
    public static readonly AKBCSharpNativeTypeInfomation Int32Q = new AKBCSharpNativeTypeInfomation("int?", true);
    public static readonly AKBCSharpNativeTypeInfomation Int64Q = new AKBCSharpNativeTypeInfomation("long?", true);
    public static readonly AKBCSharpNativeTypeInfomation StringQ = new AKBCSharpNativeTypeInfomation("string?", false);
}

public static partial class WellknownTypes {
    // AKBValue
    public static readonly AKBCSharpNativeTypeInfomation AKBValueBigInt = new AKBCSharpNativeTypeInfomation("AKBValueBigInt", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueBigIntQ = new AKBCSharpNativeTypeInfomation("AKBValueBigIntQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueBit = new AKBCSharpNativeTypeInfomation("AKBValueBit", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueBitQ = new AKBCSharpNativeTypeInfomation("AKBValueBitQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueChar = new AKBCSharpNativeTypeInfomation("AKBValueChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueCharQ = new AKBCSharpNativeTypeInfomation("AKBValueCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDate = new AKBCSharpNativeTypeInfomation("AKBValueDate", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateQ = new AKBCSharpNativeTypeInfomation("AKBValueDateQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTime = new AKBCSharpNativeTypeInfomation("AKBValueDateTime", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTimeQ = new AKBCSharpNativeTypeInfomation("AKBValueDateTimeQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTime2 = new AKBCSharpNativeTypeInfomation("AKBValueDateTime2", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTime2Q = new AKBCSharpNativeTypeInfomation("AKBValueDateTime2Q", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTimeOffset = new AKBCSharpNativeTypeInfomation("AKBValueDateTimeOffset", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDateTimeOffsetQ = new AKBCSharpNativeTypeInfomation("AKBValueDateTimeOffsetQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDecimal = new AKBCSharpNativeTypeInfomation("AKBValueDecimal", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueDecimalQ = new AKBCSharpNativeTypeInfomation("AKBValueDecimalQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueFloat = new AKBCSharpNativeTypeInfomation("AKBValueFloat", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueFloatQ = new AKBCSharpNativeTypeInfomation("AKBValueFloatQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueImage = new AKBCSharpNativeTypeInfomation("AKBValueImage", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueImageQ = new AKBCSharpNativeTypeInfomation("AKBValueImageQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueInt = new AKBCSharpNativeTypeInfomation("AKBValueInt", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueIntQ = new AKBCSharpNativeTypeInfomation("AKBValueIntQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueJson = new AKBCSharpNativeTypeInfomation("AKBValueJson", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueJsonQ = new AKBCSharpNativeTypeInfomation("AKBValueJsonQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueMoney = new AKBCSharpNativeTypeInfomation("AKBValueMoney", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueMoneyQ = new AKBCSharpNativeTypeInfomation("AKBValueMoneyQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueNChar = new AKBCSharpNativeTypeInfomation("AKBValueNChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueNCharQ = new AKBCSharpNativeTypeInfomation("AKBValueNCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueNVarChar = new AKBCSharpNativeTypeInfomation("AKBValueNVarChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueNVarCharQ = new AKBCSharpNativeTypeInfomation("AKBValueNVarCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueReal = new AKBCSharpNativeTypeInfomation("AKBValueReal", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueRealQ = new AKBCSharpNativeTypeInfomation("AKBValueRealQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallDateTime = new AKBCSharpNativeTypeInfomation("AKBValueSmallDateTime", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallDateTimeQ = new AKBCSharpNativeTypeInfomation("AKBValueSmallDateTimeQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallInt = new AKBCSharpNativeTypeInfomation("AKBValueSmallInt", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallIntQ = new AKBCSharpNativeTypeInfomation("AKBValueSmallIntQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallMoney = new AKBCSharpNativeTypeInfomation("AKBValueSmallMoney", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueSmallMoneyQ = new AKBCSharpNativeTypeInfomation("AKBValueSmallMoneyQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueStructured = new AKBCSharpNativeTypeInfomation("AKBValueStructured", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueStructuredQ = new AKBCSharpNativeTypeInfomation("AKBValueStructuredQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueTime = new AKBCSharpNativeTypeInfomation("AKBValueTime", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueTimeQ = new AKBCSharpNativeTypeInfomation("AKBValueTimeQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueRowVersion = new AKBCSharpNativeTypeInfomation("AKBValueRowVersion", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueRowVersionQ = new AKBCSharpNativeTypeInfomation("AKBValueRowVersionQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueTinyInt = new AKBCSharpNativeTypeInfomation("AKBValueTinyInt", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueTinyIntQ = new AKBCSharpNativeTypeInfomation("AKBValueTinyIntQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueUdt = new AKBCSharpNativeTypeInfomation("AKBValueUdt", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueUdtQ = new AKBCSharpNativeTypeInfomation("AKBValueUdtQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueUniqueIdentifier = new AKBCSharpNativeTypeInfomation("AKBValueUniqueIdentifier", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueUniqueIdentifierQ = new AKBCSharpNativeTypeInfomation("AKBValueUniqueIdentifierQ", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueVarChar = new AKBCSharpNativeTypeInfomation("AKBValueVarChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueVarCharQ = new AKBCSharpNativeTypeInfomation("AKBValueVarCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueXml = new AKBCSharpNativeTypeInfomation("AKBValueXml", true);
    public static readonly AKBCSharpNativeTypeInfomation AKBValueXmlQ = new AKBCSharpNativeTypeInfomation("AKBValueXmlQ", true);
}
