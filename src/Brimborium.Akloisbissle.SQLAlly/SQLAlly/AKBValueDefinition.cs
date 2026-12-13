
namespace Brimborium.Akloisbissle.SQLAlly;

/// <summary>
/// Defines metadata for a column or parameter.
/// </summary>
public abstract class AKBValueDefinition {
    /// <summary>
    /// Initializes a new instance of the <see cref="AKBValueDefinition"/> class.
    /// </summary>
    /// <param name="name">The name of the value definition.</param>
    /// <param name="ordinal">The ordinal position of the value.</param>
    /// <param name="dbType">The SQL data type of the value.</param>
    protected AKBValueDefinition(
        string name,
        int ordinal,
        System.Data.SqlDbType dbType
        ) {
        this.Name = name;
        this.Ordinal = ordinal;
        this.DbType = dbType;
    }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    // public string QName => (this.Name[0] is '@' or '[') ? this.Name : $"[{this.Name}]";

    /// <summary>
    /// Get the ordinal.
    /// </summary>
    public int Ordinal { get; }

    /// <summary>
    /// Sql Datatype
    /// </summary>
    public System.Data.SqlDbType DbType { get; }

    /// <summary>
    /// Gets a value indicating whether the value can be null.
    /// </summary>
    public abstract bool IsNullable { get; }

    public virtual Microsoft.Data.SqlClient.SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType
        };
        return parameter;
    }

    public virtual Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() {
        Microsoft.Data.SqlClient.Server.SqlMetaData schema = new(this.Name, this.DbType);
        return schema;
    }
}

/// <summary>
/// <see cref="long" />. A 64-bit signed integer.
/// </summary>
public sealed class AKBValueBigInt : AKBValueDefinition {
    public AKBValueBigInt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.BigInt) {
    }

    public override bool IsNullable => false;

    public ValueInt64 Read(SqlDataReader reader) => ValueInt64.Read(reader, this.Ordinal);
}

/// <summary>
/// A nullable <see cref="long" />. A 64-bit signed integer.
/// </summary>
public sealed class AKBValueBigIntQ : AKBValueDefinition {
    public AKBValueBigIntQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.BigInt) {
    }

    public override bool IsNullable => true;

    public ValueInt64Q Read(SqlDataReader reader) => ValueInt64Q.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="bool"/>. An unsigned numeric value that can be 0 or 1.
/// </summary>
public sealed class AKBValueBit : AKBValueDefinition {
    public AKBValueBit(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Bit) {
    }

    public override bool IsNullable => false;

    public ValueBoolean Read(SqlDataReader reader) => ValueBoolean.Read(reader, this.Ordinal);
}

/// <summary>A nullable bit value.</summary>
public sealed class AKBValueBitQ : AKBValueDefinition {
    public AKBValueBitQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Bit) {
    }

    public override bool IsNullable => true;

    public ValueBooleanQ Read(SqlDataReader reader) => ValueBooleanQ.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="string"/>. A fixed-length stream of non-Unicode characters ranging between 1 and 8,000 characters.
/// </summary>
public sealed class AKBValueChar : AKBValueDefinition {
    public AKBValueChar(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.Char) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public override bool IsNullable => false;

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>A nullable char value.</summary>
public sealed class AKBValueCharQ : AKBValueDefinition {
    public AKBValueCharQ(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.Char) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public override bool IsNullable => true;

    public int MaxLength { get; }

    public ValueStringQ Read(SqlDataReader reader) => ValueStringQ.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>
/// Date data ranging in value from January 1,1 AD through December 31, 9999 AD.
/// </summary>
public sealed class AKBValueDate : AKBValueDefinition {
    public AKBValueDate(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Date) {
    }

    public override bool IsNullable => false;

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}

/// <summary>A nullable date value.</summary>
public sealed class AKBValueDateQ : AKBValueDefinition {
    public AKBValueDateQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Date) {
    }

    public override bool IsNullable => true;

    public ValueDateTimeQ Read(SqlDataReader reader) => ValueDateTimeQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.DateTime"/>. Date and time data ranging in value from January 1, 1753 to December 31, 9999 to an accuracy of 3.33 milliseconds
/// </summary>
public sealed class AKBValueDateTime : AKBValueDefinition {
    public AKBValueDateTime(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime) {
    }

    public override bool IsNullable => false;

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}

/// <summary>A nullable datetime value.</summary>
public sealed class AKBValueDateTimeQ : AKBValueDefinition {
    public AKBValueDateTimeQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime) {
    }

    public override bool IsNullable => true;

    public ValueDateTimeQ Read(SqlDataReader reader) => ValueDateTimeQ.Read(reader, this.Ordinal);
}
/// <summary>
/// Date and time data. Date value range is from January 1,1 AD through December 31, 9999 AD.
/// Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds.
/// </summary>
public sealed class AKBValueDateTime2 : AKBValueDefinition {
    public AKBValueDateTime2(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime2) {
    }

    public override bool IsNullable => false;

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}

/// <summary>A nullable datetime2 value.</summary>
public sealed class AKBValueDateTime2Q : AKBValueDefinition {
    public AKBValueDateTime2Q(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime2) {
    }

    public override bool IsNullable => true;

    public ValueDateTimeQ Read(SqlDataReader reader) => ValueDateTimeQ.Read(reader, this.Ordinal);
}
/// <summary>
/// Date and time data with time zone awareness. Date value range is from January 1,1 AD through December 31, 9999 AD.
/// Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds. Time zone value range
/// is -14:00 through +14:00.
/// </summary>
public sealed class AKBValueDateTimeOffset : AKBValueDefinition {
    public AKBValueDateTimeOffset(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTimeOffset) {
    }

    public override bool IsNullable => false;

    public ValueDateTimeOffset Read(SqlDataReader reader) => ValueDateTimeOffset.Read(reader, this.Ordinal);
}

/// <summary>A nullable datetimeoffset value.</summary>
public sealed class AKBValueDateTimeOffsetQ : AKBValueDefinition {
    public AKBValueDateTimeOffsetQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.DateTimeOffset) {
    }

    public override bool IsNullable => true;

    public ValueDateTimeOffsetQ Read(SqlDataReader reader) => ValueDateTimeOffsetQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="decimal"/>. A fixed precision and scale numeric value between -10 <sup>38</sup> -1 and 10 <sup>38</sup> -1.
/// </summary>
public sealed class AKBValueDecimal : AKBValueDefinition {
    public AKBValueDecimal(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Decimal) {
    }

    public override bool IsNullable => false;

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}

/// <summary>A nullable decimal value.</summary>
public sealed class AKBValueDecimalQ : AKBValueDefinition {
    public AKBValueDecimalQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Decimal) {
    }

    public override bool IsNullable => true;

    public ValueDecimalQ Read(SqlDataReader reader) => ValueDecimalQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="double"/>. A floating point number within the range of -1.79E +308 through 1.79E +308.
/// </summary>
public sealed class AKBValueFloat : AKBValueDefinition {
    public AKBValueFloat(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Float) {
    }

    public override bool IsNullable => false;

    public ValueDouble Read(SqlDataReader reader) => ValueDouble.Read(reader, this.Ordinal);
}

/// <summary>A nullable float value.</summary>
public sealed class AKBValueFloatQ : AKBValueDefinition {
    public AKBValueFloatQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Float) {
    }

    public override bool IsNullable => true;

    public ValueDoubleQ Read(SqlDataReader reader) => ValueDoubleQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="Array"/> of type <see cref="byte"/>. A variable-length stream of binary data ranging from 0 to 2 <sup>31</sup> -1
/// (or 2,147,483,647) bytes.
/// </summary>
public sealed class AKBValueImage : AKBValueDefinition {
    public AKBValueImage(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Image) {
    }

    public override bool IsNullable => false;

    // TODO: Read
}

/// <summary>A nullable image value.</summary>
public sealed class AKBValueImageQ : AKBValueDefinition {
    public AKBValueImageQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Image) {
    }

    public override bool IsNullable => true;

    // TODO: Read
}
/// <summary>
/// <see cref="int"/>. A 32-bit signed integer.
/// </summary>
public sealed class AKBValueInt : AKBValueDefinition {
    public AKBValueInt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Int) {
    }

    public override bool IsNullable => false;

    public ValueInt32 Read(SqlDataReader reader) => ValueInt32.Read(reader, this.Ordinal);
}

/// <summary>A nullable int value.</summary>
public sealed class AKBValueIntQ : AKBValueDefinition {
    public AKBValueIntQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Int) {
    }

    public override bool IsNullable => true;

    public ValueInt32Q Read(SqlDataReader reader) => ValueInt32Q.Read(reader, this.Ordinal);
}
/// <summary>
/// A JSON value.
/// </summary>
public sealed class AKBValueJson : AKBValueDefinition {
    public AKBValueJson(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Json) {
    }

    public override bool IsNullable => false;

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);
}

/// <summary>A nullable JSON value.</summary>
public sealed class AKBValueJsonQ : AKBValueDefinition {
    public AKBValueJsonQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Json) {
    }

    public override bool IsNullable => true;

    public ValueStringQ Read(SqlDataReader reader) => ValueStringQ.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="decimal"/>. A currency value ranging from -2 <sup>63</sup> (or -9,223,372,036,854,775,808) to 2 <sup>63</sup>
/// -1 (or +9,223,372,036,854,775,807) with an accuracy to a ten-thousandth of a currency unit.
/// </summary>
public sealed class AKBValueMoney : AKBValueDefinition {
    public AKBValueMoney(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Money) {
    }

    public override bool IsNullable => false;

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}

/// <summary>A nullable money value.</summary>
public sealed class AKBValueMoneyQ : AKBValueDefinition {
    public AKBValueMoneyQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Money) {
    }

    public override bool IsNullable => true;

    public ValueDecimalQ Read(SqlDataReader reader) => ValueDecimalQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="string"/>. A fixed-length stream of Unicode characters ranging between 1 and 4,000 characters.
/// </summary>
public sealed class AKBValueNChar : AKBValueDefinition {
    public AKBValueNChar(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public override bool IsNullable => false;

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>A nullable nchar value.</summary>
public sealed class AKBValueNCharQ : AKBValueDefinition {
    public AKBValueNCharQ(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public override bool IsNullable => true;

    public int MaxLength { get; }

    public ValueStringQ Read(SqlDataReader reader) => ValueStringQ.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>
/// <see cref="string"/>. A variable-length stream of Unicode characters ranging between 1 and 4,000 characters. Implicit
/// conversion fails if the string is greater than 4,000 characters. Explicitly set the object when working with strings
/// longer than 4,000 characters. Use <see cref="F:System.Data.SqlDbType.NVarChar"/> when the database column is
/// <see langword="nvarchar(max)"/>.
/// </summary>
public sealed class AKBValueNVarChar : AKBValueDefinition {
    public AKBValueNVarChar(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NVarChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : -1;
    }

    public override bool IsNullable => false;

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>A nullable nvarchar value.</summary>
public sealed class AKBValueNVarCharQ : AKBValueDefinition {
    public AKBValueNVarCharQ(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NVarChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : -1;
    }

    public override bool IsNullable => true;

    public int MaxLength { get; }

    public ValueStringQ Read(SqlDataReader reader) => ValueStringQ.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>
/// <see cref="float"/>. A floating point number within the range of -3.40E +38 through 3.40E +38.
/// </summary>
public sealed class AKBValueReal : AKBValueDefinition {
    public AKBValueReal(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Real) {
    }

    public override bool IsNullable => false;

    public ValueFloat Read(SqlDataReader reader) => ValueFloat.Read(reader, this.Ordinal);
}

/// <summary>A nullable real value.</summary>
public sealed class AKBValueRealQ : AKBValueDefinition {
    public AKBValueRealQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Real) {
    }

    public override bool IsNullable => true;

    public ValueFloatQ Read(SqlDataReader reader) => ValueFloatQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.DateTime"/>. Date and time data ranging in value from January 1, 1900 to June 6, 2079 to an accuracy of one minute.
/// </summary>
public sealed class AKBValueSmallDateTime : AKBValueDefinition {
    public AKBValueSmallDateTime(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallDateTime) {
    }

    public override bool IsNullable => false;

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}

/// <summary>A nullable smalldatetime value.</summary>
public sealed class AKBValueSmallDateTimeQ : AKBValueDefinition {
    public AKBValueSmallDateTimeQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallDateTime) {
    }

    public override bool IsNullable => true;

    public ValueDateTimeQ Read(SqlDataReader reader) => ValueDateTimeQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="short"/>. A 16-bit signed integer.
/// </summary>
public sealed class AKBValueSmallInt : AKBValueDefinition {
    public AKBValueSmallInt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallInt) {
    }

    public override bool IsNullable => false;

    public ValueInt16 Read(SqlDataReader reader) => ValueInt16.Read(reader, this.Ordinal);
}

/// <summary>A nullable smallint value.</summary>
public sealed class AKBValueSmallIntQ : AKBValueDefinition {
    public AKBValueSmallIntQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallInt) {
    }

    public override bool IsNullable => true;

    public ValueInt16Q Read(SqlDataReader reader) => ValueInt16Q.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="decimal"/>. A currency value ranging from -214,748.3648 to +214,748.3647 with an accuracy to a ten-thousandth of a currency unit.
/// </summary>
public sealed class AKBValueSmallMoney : AKBValueDefinition {
    public AKBValueSmallMoney(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallMoney) {
    }

    public override bool IsNullable => false;

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}

/// <summary>A nullable smallmoney value.</summary>
public sealed class AKBValueSmallMoneyQ : AKBValueDefinition {
    public AKBValueSmallMoneyQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.SmallMoney) {
    }

    public override bool IsNullable => true;

    public ValueDecimalQ Read(SqlDataReader reader) => ValueDecimalQ.Read(reader, this.Ordinal);
}
/// <summary>
/// A special data type for specifying structured data contained in table-valued parameters.
/// </summary>
public sealed class AKBValueStructured : AKBValueDefinition {
    public AKBValueStructured(
        string name,
        int ordinal,
        string typeName
        ) : base(name, ordinal, System.Data.SqlDbType.Structured) {
        this.TypeName = typeName;
    }

    public override bool IsNullable => false;

    public string TypeName { get; }

    public override Microsoft.Data.SqlClient.SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType,
            TypeName = this.TypeName
        };
        return parameter;
    }

    public override SqlMetaData CreateSqlMetaData() {
        throw new NotSupportedException("CreateSqlMetaData is not supported for structured types.");
    }
}

/// <summary>A nullable structured value definition.</summary>
public sealed class AKBValueStructuredQ : AKBValueDefinition {
    public AKBValueStructuredQ(
        string name,
        int ordinal,
        string typeName
        ) : base(name, ordinal, System.Data.SqlDbType.Structured) {
        this.TypeName = typeName;
    }

    public override bool IsNullable => true;

    public string TypeName { get; }
}

/// <summary>
/// Time data based on a 24-hour clock. Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds.
/// Corresponds to a SQL Server <see langword="time"/> value.
/// </summary>
public sealed class AKBValueTime : AKBValueDefinition {
    public AKBValueTime(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Time) {
    }

    public override bool IsNullable => false;

    public ValueTimeOnly Read(SqlDataReader reader) => ValueTimeOnly.Read(reader, this.Ordinal);
}

/// <summary>A nullable time value.</summary>
public sealed class AKBValueTimeQ : AKBValueDefinition {
    public AKBValueTimeQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Time) {
    }

    public override bool IsNullable => true;

    public ValueTimeOnlyQ Read(SqlDataReader reader) => ValueTimeOnlyQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.Array"/> of type <see cref="byte"/>. Automatically generated binary numbers, which are guaranteed to be unique within a database. <see langword="timestamp"/> is used typically as a mechanism for version-stamping table rows. The storage size is 8 bytes.
/// </summary>
public sealed class AKBValueRowVersion : AKBValueDefinition {
    public AKBValueRowVersion(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Timestamp) {
    }

    public override bool IsNullable => false;

    public ValueRowVersion Read(SqlDataReader reader) => ValueRowVersion.Read(reader, this.Ordinal);
}

/// <summary>A nullable rowversion value.</summary>
public sealed class AKBValueRowVersionQ : AKBValueDefinition {
    public AKBValueRowVersionQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Timestamp) {
    }

    public override bool IsNullable => true;

    public ValueRowVersionQ Read(SqlDataReader reader) => ValueRowVersionQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="byte"/>. An 8-bit unsigned integer.
/// </summary>
public sealed class AKBValueTinyInt : AKBValueDefinition {
    public AKBValueTinyInt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.TinyInt) {
    }

    public override bool IsNullable => false;

    public ValueByte Read(SqlDataReader reader) => ValueByte.Read(reader, this.Ordinal);
}

/// <summary>A nullable tinyint value.</summary>
public sealed class AKBValueTinyIntQ : AKBValueDefinition {
    public AKBValueTinyIntQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.TinyInt) {
    }

    public override bool IsNullable => true;

    public ValueByteQ Read(SqlDataReader reader) => ValueByteQ.Read(reader, this.Ordinal);
}
#if false
/// <summary>
/// A SQL Server user-defined type (UDT).
/// </summary>
public sealed class AKBValueUdt : AKBValueDefinition {
    public AKBValueUdt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Udt, false) {
    }
}

/// <summary>A nullable user-defined type value.</summary>
public sealed class AKBValueUdtQ : AKBValueDefinition {
    public AKBValueUdtQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Udt, true) {
    }
}
#endif
/// <summary>
/// <see cref="Guid"/>. A globally unique identifier (or GUID).
/// </summary>
public sealed class AKBValueUniqueIdentifier : AKBValueDefinition {
    public AKBValueUniqueIdentifier(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.UniqueIdentifier) {
    }

    public override bool IsNullable => false;

    public ValueGuid Read(SqlDataReader reader) => ValueGuid.Read(reader, this.Ordinal);
}

/// <summary>A nullable uniqueidentifier value.</summary>
public sealed class AKBValueUniqueIdentifierQ : AKBValueDefinition {
    public AKBValueUniqueIdentifierQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.UniqueIdentifier) {
    }

    public override bool IsNullable => true;

    public ValueGuidQ Read(SqlDataReader reader) => ValueGuidQ.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="string"/>. A variable-length stream of non-Unicode characters ranging between 1 and 8,000 characters.
/// Use <see cref="F:System.Data.SqlDbType.VarChar"/> when the database column is <see langword="varchar(max)"/>.
/// </summary>
public sealed class AKBValueVarChar : AKBValueDefinition {
    public AKBValueVarChar(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.VarChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : -1;
    }

    public override bool IsNullable => false;

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>A nullable varchar value.</summary>
public sealed class AKBValueVarCharQ : AKBValueDefinition {
    public AKBValueVarCharQ(
        string name,
        int ordinal,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.VarChar) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : -1;
    }

    public override bool IsNullable => true;

    public int MaxLength { get; }

    public ValueStringQ Read(SqlDataReader reader) => ValueStringQ.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() => new() { ParameterName = this.Name, SqlDbType = this.DbType, Size = this.MaxLength };

    public override Microsoft.Data.SqlClient.Server.SqlMetaData CreateSqlMetaData() => new(this.Name, this.DbType, this.MaxLength);
}

/// <summary>
/// An XML value. Obtain the XML as a string using the <see cref="M:Microsoft.Data.SqlClient.SqlDataReader.GetValue(System.Int32)"/> method or
/// <see cref="P:System.Data.SqlTypes.SqlXml.Value"/> property, or as an <see cref="T:System.Xml.XmlReader"/> by calling the
/// <see cref="M:System.Data.SqlTypes.SqlXml.CreateReader"/> method.
/// </summary>
public sealed class AKBValueXml : AKBValueDefinition {
    public AKBValueXml(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Xml) {
    }

    public override bool IsNullable => false;

    // TODO: Read
}

/// <summary>A nullable XML value.</summary>
public sealed class AKBValueXmlQ : AKBValueDefinition {
    public AKBValueXmlQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.Xml) {
    }

    public override bool IsNullable => true;

    // TODO: Read
}