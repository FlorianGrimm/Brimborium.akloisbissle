namespace Brimborium.Akloisbissle.SQLAlly;

public abstract class AKBValueDefinition {
    protected AKBValueDefinition(
        string name,
        int ordinal,
        System.Data.SqlDbType dbType,
        bool isNullable
        ) {
        this.Name = name;
        this.Ordinal = ordinal;
        this.DbType = dbType;
        this.IsNullable = isNullable;
    }
    public string Name { get; }
    public int Ordinal { get; }
    public System.Data.SqlDbType DbType { get; }
    public bool IsNullable { get; }

    public virtual Microsoft.Data.SqlClient.SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType
        };
        return parameter;
    }
}

/// <summary>
/// <see cref="long" />. A 64-bit signed integer.
/// </summary>
public sealed class AKBValueBigInt : AKBValueDefinition {
    public AKBValueBigInt(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.BigInt, false) {
    }

    public ValueInt64 Read(SqlDataReader reader) => ValueInt64.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="long" />. A 64-bit signed integer.
/// </summary>
public sealed class AKBValueBigIntQ : AKBValueDefinition {
    public AKBValueBigIntQ(
        string name,
        int ordinal
        ) : base(name, ordinal, System.Data.SqlDbType.BigInt, true) {
    }

    public ValueInt64 Read(SqlDataReader reader) => ValueInt64.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="bool"/>. An unsigned numeric value that can be 0, 1, or <see langword="null"/>
/// </summary>
public sealed class AKBValueBit : AKBValueDefinition {
    public AKBValueBit(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Bit, isNullable) {
    }

    public ValueBoolean Read(SqlDataReader reader) => ValueBoolean.Read(reader, this.Ordinal);
}

/// <summary>
/// <see cref="string"/>. A fixed-length stream of non-Unicode characters ranging between 1 and 8,000 characters.
/// </summary>
public sealed class AKBValueChar : AKBValueDefinition {
    public AKBValueChar(
        string name,
        int ordinal,
        bool isNullable,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.Char, isNullable) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType,
            Size = this.MaxLength
        };
        return parameter;
    }
}

/// <summary>
/// Date data ranging in value from January 1,1 AD through December 31, 9999 AD.
/// </summary>
public sealed class AKBValueDate : AKBValueDefinition {
    public AKBValueDate(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Date, isNullable) {
    }

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.DateTime"/>. Date and time data ranging in value from January 1, 1753 to December 31, 9999 to an accuracy of 3.33 milliseconds
/// </summary>
public sealed class AKBValueDateTime : AKBValueDefinition {
    public AKBValueDateTime(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime, isNullable) {
    }

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}
/// <summary>
/// Date and time data. Date value range is from January 1,1 AD through December 31, 9999 AD.
/// Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds.
/// </summary>
public sealed class AKBValueDateTime2 : AKBValueDefinition {
    public AKBValueDateTime2(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.DateTime2, isNullable) {
    }

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}
/// <summary>
/// Date and time data with time zone awareness. Date value range is from January 1,1 AD through December 31, 9999 AD.
/// Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds. Time zone value range
/// is -14:00 through +14:00.
/// </summary>
public sealed class AKBValueDateTimeOffset : AKBValueDefinition {
    public AKBValueDateTimeOffset(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.DateTimeOffset, isNullable) {
    }

    public ValueDateTimeOffset Read(SqlDataReader reader) => ValueDateTimeOffset.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="decimal"/>. A fixed precision and scale numeric value between -10 <sup>38</sup> -1 and 10 <sup>38</sup> -1.
/// </summary>
public sealed class AKBValueDecimal : AKBValueDefinition {
    public AKBValueDecimal(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Decimal, isNullable) {
    }

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="double"/>. A floating point number within the range of -1.79E +308 through 1.79E +308.
/// </summary>
public sealed class AKBValueFloat : AKBValueDefinition {
    public AKBValueFloat(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Float, isNullable) {
    }

    public ValueDouble Read(SqlDataReader reader) => ValueDouble.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="Array"/> of type <see cref="byte"/>. A variable-length stream of binary data ranging from 0 to 2 <sup>31</sup> -1
/// (or 2,147,483,647) bytes.
/// </summary>
public sealed class AKBValueImage : AKBValueDefinition {
    public AKBValueImage(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Image, isNullable) {
    }
}
/// <summary>
/// <see cref="int"/>. A 32-bit signed integer.
/// </summary>
public sealed class AKBValueInt : AKBValueDefinition {
    public AKBValueInt(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Int, isNullable) {
    }

    public ValueInt32 Read(SqlDataReader reader) => ValueInt32.Read(reader, this.Ordinal);
}
/// <summary>
/// A JSON value.
/// </summary>
public sealed class AKBValueJson : AKBValueDefinition {
    public AKBValueJson(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Json, isNullable) {
    }
}
/// <summary>
/// <see cref="decimal"/>. A currency value ranging from -2 <sup>63</sup> (or -9,223,372,036,854,775,808) to 2 <sup>63</sup>
/// -1 (or +9,223,372,036,854,775,807) with an accuracy to a ten-thousandth of a currency unit.
/// </summary>
public sealed class AKBValueMoney : AKBValueDefinition {
    public AKBValueMoney(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Money, isNullable) {
    }

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="string"/>. A fixed-length stream of Unicode characters ranging between 1 and 4,000 characters.
/// </summary>
public sealed class AKBValueNChar : AKBValueDefinition {
    public AKBValueNChar(
        string name,
        int ordinal,
        bool isNullable,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NChar, isNullable) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : 8000;
    }

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType,
            Size = this.MaxLength
        };
        return parameter;
    }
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
        bool isNullable,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.NVarChar, isNullable) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : int.MaxValue;
    }

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType,
            Size = this.MaxLength
        };
        return parameter;
    }
}
/// <summary>
/// <see cref="float"/>. A floating point number within the range of -3.40E +38 through 3.40E +38.
/// </summary>
public sealed class AKBValueReal : AKBValueDefinition {
    public AKBValueReal(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Real, isNullable) {
    }

    public ValueFloat Read(SqlDataReader reader) => ValueFloat.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.DateTime"/>. Date and time data ranging in value from January 1, 1900 to June 6, 2079 to an accuracy of one minute.
/// </summary>
public sealed class AKBValueSmallDateTime : AKBValueDefinition {
    public AKBValueSmallDateTime(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.SmallDateTime, isNullable) {
    }

    public ValueDateTime Read(SqlDataReader reader) => ValueDateTime.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="short"/>. A 16-bit signed integer.
/// </summary>
public sealed class AKBValueSmallInt : AKBValueDefinition {
    public AKBValueSmallInt(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.SmallInt, isNullable) {
    }

    public ValueInt16 Read(SqlDataReader reader) => ValueInt16.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="decimal"/>. A currency value ranging from -214,748.3648 to +214,748.3647 with an accuracy to a ten-thousandth of a currency unit.
/// </summary>
public sealed class AKBValueSmallMoney : AKBValueDefinition {
    public AKBValueSmallMoney(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.SmallMoney, isNullable) {
    }

    public ValueDecimal Read(SqlDataReader reader) => ValueDecimal.Read(reader, this.Ordinal);
}
/// <summary>
/// A special data type for specifying structured data contained in table-valued parameters.
/// </summary>
public sealed class AKBValueStructured : AKBValueDefinition {
    public AKBValueStructured(
        string name,
        int ordinal,
        bool isNullable,
        string typeName
        ) : base(name, ordinal, System.Data.SqlDbType.Structured, isNullable) {
        this.TypeName = typeName;
    }

    public string TypeName { get; }
}

/// <summary>
/// Time data based on a 24-hour clock. Time value range is 00:00:00 through 23:59:59.9999999 with an accuracy of 100 nanoseconds.
/// Corresponds to a SQL Server <see langword="time"/> value.
/// </summary>
public sealed class AKBValueTime : AKBValueDefinition {
    public AKBValueTime(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Time, isNullable) {
    }

    public ValueTimeOnly Read(SqlDataReader reader) => ValueTimeOnly.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="System.Array"/> of type <see cref="byte"/>. Automatically generated binary numbers, which are guaranteed to be unique within a database. <see langword="timestamp"/> is used typically as a mechanism for version-stamping table rows. The storage size is 8 bytes.
/// </summary>
public sealed class AKBValueRowVersion : AKBValueDefinition {
    public AKBValueRowVersion(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Timestamp, isNullable) {
    }

    public ValueRowVersion Read(SqlDataReader reader) => ValueRowVersion.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="byte"/>. An 8-bit unsigned integer.
/// </summary>
public sealed class AKBValueTinyInt : AKBValueDefinition {
    public AKBValueTinyInt(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.TinyInt, isNullable) {
    }
}
#if false
/// <summary>
/// A SQL Server user-defined type (UDT).
/// </summary>
public sealed class AKBValueUdt : AKBValueDefinition {
    public AKBValueUdt(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Udt, isNullable) {
    }
}
#endif
/// <summary>
/// <see cref="Guid"/>. A globally unique identifier (or GUID).
/// </summary>
public sealed class AKBValueUniqueIdentifier : AKBValueDefinition {
    public AKBValueUniqueIdentifier(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.UniqueIdentifier, isNullable) {
    }

    public ValueGuid Read(SqlDataReader reader) => ValueGuid.Read(reader, this.Ordinal);
}
/// <summary>
/// <see cref="string"/>. A variable-length stream of non-Unicode characters ranging between 1 and 8,000 characters.
/// Use <see cref="F:System.Data.SqlDbType.VarChar"/> when the database column is <see langword="varchar(max)"/>.
/// </summary>
public sealed class AKBValueVarChar : AKBValueDefinition {
    public AKBValueVarChar(
        string name,
        int ordinal,
        bool isNullable,
        int maxLength
        ) : base(name, ordinal, System.Data.SqlDbType.VarChar, isNullable) {
        this.MaxLength = (maxLength is > 0 and < 8000) ? maxLength : int.MaxValue;
    }

    public int MaxLength { get; }

    public ValueString Read(SqlDataReader reader) => ValueString.Read(reader, this.Ordinal);

    public override SqlParameter CreateParameter() {
        Microsoft.Data.SqlClient.SqlParameter parameter = new() {
            ParameterName = this.Name,
            SqlDbType = this.DbType,
            Size = this.MaxLength
        };
        return parameter;
    }
}
/// <summary>
/// An XML value. Obtain the XML as a string using the <see cref="M:Microsoft.Data.SqlClient.SqlDataReader.GetValue(System.Int32)"/> method or
/// <see cref="P:System.Data.SqlTypes.SqlXml.Value"/> property, or as an <see cref="T:System.Xml.XmlReader"/> by calling the
/// <see cref="M:System.Data.SqlTypes.SqlXml.CreateReader"/> method.
/// </summary>
public sealed class AKBValueXml : AKBValueDefinition {
    public AKBValueXml(
        string name,
        int ordinal,
        bool isNullable
        ) : base(name, ordinal, System.Data.SqlDbType.Xml, isNullable) {
    }
}