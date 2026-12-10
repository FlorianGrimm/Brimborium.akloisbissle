namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueByte {
    public static ValueByte Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetByte(ordinal);
            return new ValueByte(value);
        }
    }
    public bool IsNull => false;
    public readonly byte Value;

    public ValueByte(byte value) {
        this.Value = value;
    }
}

public readonly struct ValueByteQ {
    public static ValueByteQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueByteQ(default);
        } else {
            var value = sqlDataReader.GetByte(ordinal);
            return new ValueByteQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly byte? Value;

    public ValueByteQ(byte? value) {
        this.Value = value;
    }
}

