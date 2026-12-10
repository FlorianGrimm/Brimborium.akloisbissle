namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt64 {
    public static ValueInt64 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetInt64(ordinal);
            return new ValueInt64(value);
        }
    }
    public bool IsNull => false;
    public readonly long Value;

    public ValueInt64(long value) {
        this.Value = value;
    }
}

public readonly struct ValueInt64Q {
    public static ValueInt64Q Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt64Q(default);
        } else {
            var value = sqlDataReader.GetInt64(ordinal);
            return new ValueInt64Q(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly long? Value;

    public ValueInt64Q(long? value) {
        this.Value = value;
    }
}
