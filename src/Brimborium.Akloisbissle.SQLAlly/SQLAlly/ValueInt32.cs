namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt32 {
    public static ValueInt32 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetInt32(ordinal);
            return new ValueInt32(value);
        }
    }
    public bool IsNull => false;
    public readonly int Value;

    public ValueInt32(int value) {
        this.Value = value;
    }
}

public readonly struct ValueInt32Q {
    public static ValueInt32Q Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt32Q(default);
        } else {
            var value = sqlDataReader.GetInt32(ordinal);
            return new ValueInt32Q(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly int? Value;

    public ValueInt32Q(int? value) {
        this.Value = value;
    }
}
