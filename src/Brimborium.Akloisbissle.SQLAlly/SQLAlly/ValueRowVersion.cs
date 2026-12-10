namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueRowVersion {
    public static ValueRowVersion Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            byte[] buffer = new byte[8];
            sqlDataReader.GetBytes(ordinal, 0, buffer, 0, buffer.Length);
            var value = ConverterRowVersion.ConvertRowVersionBytesToULong(buffer);
            return new ValueRowVersion(value);
        }
    }
    public bool IsNull => false;
    public readonly ulong Value;

    public ValueRowVersion(ulong value) {
        this.Value = value;
    }
}

public readonly struct ValueRowVersionQ {
    public static ValueRowVersionQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueRowVersionQ(default);
        } else {
            byte[] buffer = new byte[8];
            sqlDataReader.GetBytes(ordinal, 0, buffer, 0, buffer.Length);
            var value = ConverterRowVersion.ConvertRowVersionBytesToULong(buffer);
            return new ValueRowVersionQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly ulong? Value;

    public ValueRowVersionQ(ulong? value) {
        this.Value = value;
    }
}