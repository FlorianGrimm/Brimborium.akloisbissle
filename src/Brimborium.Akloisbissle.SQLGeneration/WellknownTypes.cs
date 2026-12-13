namespace Brimborium.Akloisbissle.SQLGeneration;

public static partial class WellknownTypes {
    // Not Nullable
    public static readonly AKBNativeTypeInfomation Boolean = new AKBNativeTypeInfomation("bool", true);
    public static readonly AKBNativeTypeInfomation ByteArray = new AKBNativeTypeInfomation("byte[]", false);
    public static readonly AKBNativeTypeInfomation Decimal = new AKBNativeTypeInfomation("decimal", true);
    public static readonly AKBNativeTypeInfomation DateOnly = new AKBNativeTypeInfomation("global::System.DateOnly", true);
    public static readonly AKBNativeTypeInfomation DateTime = new AKBNativeTypeInfomation("global::System.DateTime", true);
    public static readonly AKBNativeTypeInfomation DateTimeOffset = new AKBNativeTypeInfomation("global::System.DateTimeOffset", true);
    public static readonly AKBNativeTypeInfomation Double = new AKBNativeTypeInfomation("double", true);
    public static readonly AKBNativeTypeInfomation Guid = new AKBNativeTypeInfomation("global::System.Guid", true);
    public static readonly AKBNativeTypeInfomation Float = new AKBNativeTypeInfomation("float", true);
    public static readonly AKBNativeTypeInfomation Int8 = new AKBNativeTypeInfomation("byte", true);
    public static readonly AKBNativeTypeInfomation Int16 = new AKBNativeTypeInfomation("short", true);
    public static readonly AKBNativeTypeInfomation Int32 = new AKBNativeTypeInfomation("int", true);
    public static readonly AKBNativeTypeInfomation Int64 = new AKBNativeTypeInfomation("long", true);
    public static readonly AKBNativeTypeInfomation String = new AKBNativeTypeInfomation("string", false);
}

public static partial class WellknownTypes {
    // Nullable
    public static readonly AKBNativeTypeInfomation BooleanQ = new AKBNativeTypeInfomation("bool?", true);
    public static readonly AKBNativeTypeInfomation ByteArrayQ = new AKBNativeTypeInfomation("byte[]?", false);
    public static readonly AKBNativeTypeInfomation DecimalQ = new AKBNativeTypeInfomation("decimal?", true);
    public static readonly AKBNativeTypeInfomation DateOnlyQ = new AKBNativeTypeInfomation("global::System.DateOnly?", true);
    public static readonly AKBNativeTypeInfomation DateTimeQ = new AKBNativeTypeInfomation("global::System.DateTime?", true);
    public static readonly AKBNativeTypeInfomation DateTimeOffsetQ = new AKBNativeTypeInfomation("global::System.DateTimeOffset?", true);
    public static readonly AKBNativeTypeInfomation DoubleQ = new AKBNativeTypeInfomation("double?", true);
    public static readonly AKBNativeTypeInfomation GuidQ = new AKBNativeTypeInfomation("global::System.Guid?", true);
    public static readonly AKBNativeTypeInfomation FloatQ = new AKBNativeTypeInfomation("float?", true);
    public static readonly AKBNativeTypeInfomation Int8Q = new AKBNativeTypeInfomation("byte?", true);
    public static readonly AKBNativeTypeInfomation Int16Q = new AKBNativeTypeInfomation("short?", true);
    public static readonly AKBNativeTypeInfomation Int32Q = new AKBNativeTypeInfomation("int?", true);
    public static readonly AKBNativeTypeInfomation Int64Q = new AKBNativeTypeInfomation("long?", true);
    public static readonly AKBNativeTypeInfomation StringQ = new AKBNativeTypeInfomation("string?", false);
}

public static partial class WellknownTypes {
    // AKBValue
    public static readonly AKBNativeTypeInfomation AKBValueBigInt = new AKBNativeTypeInfomation("AKBValueBigInt", true);
    public static readonly AKBNativeTypeInfomation AKBValueBigIntQ = new AKBNativeTypeInfomation("AKBValueBigIntQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueBit = new AKBNativeTypeInfomation("AKBValueBit", true);
    public static readonly AKBNativeTypeInfomation AKBValueBitQ = new AKBNativeTypeInfomation("AKBValueBitQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueChar = new AKBNativeTypeInfomation("AKBValueChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueCharQ = new AKBNativeTypeInfomation("AKBValueCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueDate = new AKBNativeTypeInfomation("AKBValueDate", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateQ = new AKBNativeTypeInfomation("AKBValueDateQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTime = new AKBNativeTypeInfomation("AKBValueDateTime", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTimeQ = new AKBNativeTypeInfomation("AKBValueDateTimeQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTime2 = new AKBNativeTypeInfomation("AKBValueDateTime2", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTime2Q = new AKBNativeTypeInfomation("AKBValueDateTime2Q", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTimeOffset = new AKBNativeTypeInfomation("AKBValueDateTimeOffset", true);
    public static readonly AKBNativeTypeInfomation AKBValueDateTimeOffsetQ = new AKBNativeTypeInfomation("AKBValueDateTimeOffsetQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueDecimal = new AKBNativeTypeInfomation("AKBValueDecimal", true);
    public static readonly AKBNativeTypeInfomation AKBValueDecimalQ = new AKBNativeTypeInfomation("AKBValueDecimalQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueFloat = new AKBNativeTypeInfomation("AKBValueFloat", true);
    public static readonly AKBNativeTypeInfomation AKBValueFloatQ = new AKBNativeTypeInfomation("AKBValueFloatQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueImage = new AKBNativeTypeInfomation("AKBValueImage", true);
    public static readonly AKBNativeTypeInfomation AKBValueImageQ = new AKBNativeTypeInfomation("AKBValueImageQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueInt = new AKBNativeTypeInfomation("AKBValueInt", true);
    public static readonly AKBNativeTypeInfomation AKBValueIntQ = new AKBNativeTypeInfomation("AKBValueIntQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueJson = new AKBNativeTypeInfomation("AKBValueJson", true);
    public static readonly AKBNativeTypeInfomation AKBValueJsonQ = new AKBNativeTypeInfomation("AKBValueJsonQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueMoney = new AKBNativeTypeInfomation("AKBValueMoney", true);
    public static readonly AKBNativeTypeInfomation AKBValueMoneyQ = new AKBNativeTypeInfomation("AKBValueMoneyQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueNChar = new AKBNativeTypeInfomation("AKBValueNChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueNCharQ = new AKBNativeTypeInfomation("AKBValueNCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueNVarChar = new AKBNativeTypeInfomation("AKBValueNVarChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueNVarCharQ = new AKBNativeTypeInfomation("AKBValueNVarCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueReal = new AKBNativeTypeInfomation("AKBValueReal", true);
    public static readonly AKBNativeTypeInfomation AKBValueRealQ = new AKBNativeTypeInfomation("AKBValueRealQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallDateTime = new AKBNativeTypeInfomation("AKBValueSmallDateTime", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallDateTimeQ = new AKBNativeTypeInfomation("AKBValueSmallDateTimeQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallInt = new AKBNativeTypeInfomation("AKBValueSmallInt", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallIntQ = new AKBNativeTypeInfomation("AKBValueSmallIntQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallMoney = new AKBNativeTypeInfomation("AKBValueSmallMoney", true);
    public static readonly AKBNativeTypeInfomation AKBValueSmallMoneyQ = new AKBNativeTypeInfomation("AKBValueSmallMoneyQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueStructured = new AKBNativeTypeInfomation("AKBValueStructured", true);
    public static readonly AKBNativeTypeInfomation AKBValueStructuredQ = new AKBNativeTypeInfomation("AKBValueStructuredQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueTime = new AKBNativeTypeInfomation("AKBValueTime", true);
    public static readonly AKBNativeTypeInfomation AKBValueTimeQ = new AKBNativeTypeInfomation("AKBValueTimeQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueRowVersion = new AKBNativeTypeInfomation("AKBValueRowVersion", true);
    public static readonly AKBNativeTypeInfomation AKBValueRowVersionQ = new AKBNativeTypeInfomation("AKBValueRowVersionQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueTinyInt = new AKBNativeTypeInfomation("AKBValueTinyInt", true);
    public static readonly AKBNativeTypeInfomation AKBValueTinyIntQ = new AKBNativeTypeInfomation("AKBValueTinyIntQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueUdt = new AKBNativeTypeInfomation("AKBValueUdt", true);
    public static readonly AKBNativeTypeInfomation AKBValueUdtQ = new AKBNativeTypeInfomation("AKBValueUdtQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueUniqueIdentifier = new AKBNativeTypeInfomation("AKBValueUniqueIdentifier", true);
    public static readonly AKBNativeTypeInfomation AKBValueUniqueIdentifierQ = new AKBNativeTypeInfomation("AKBValueUniqueIdentifierQ", true);
    public static readonly AKBNativeTypeInfomation AKBValueVarChar = new AKBNativeTypeInfomation("AKBValueVarChar", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueVarCharQ = new AKBNativeTypeInfomation("AKBValueVarCharQ", true, ExtraConstructorArguments: ["MaxLength"]);
    public static readonly AKBNativeTypeInfomation AKBValueXml = new AKBNativeTypeInfomation("AKBValueXml", true);
    public static readonly AKBNativeTypeInfomation AKBValueXmlQ = new AKBNativeTypeInfomation("AKBValueXmlQ", true);
}
