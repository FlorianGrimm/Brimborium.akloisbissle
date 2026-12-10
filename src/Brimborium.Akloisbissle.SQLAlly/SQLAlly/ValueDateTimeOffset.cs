namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateTimeOffset {
    public static ValueDateTimeOffset Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetDateTimeOffset(ordinal);
            return new ValueDateTimeOffset(value);
        }
    }
    public bool IsNull => false;
    public readonly DateTimeOffset Value;

    public ValueDateTimeOffset(DateTimeOffset value) {
        this.Value = value;
    }
}

public readonly struct ValueDateTimeOffsetQ {
    public static ValueDateTimeOffsetQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateTimeOffsetQ(default);
        } else {
            var value = sqlDataReader.GetDateTimeOffset(ordinal);
            return new ValueDateTimeOffsetQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly DateTimeOffset? Value;

    public ValueDateTimeOffsetQ(DateTimeOffset? value) {
        this.Value = value;
    }
}
