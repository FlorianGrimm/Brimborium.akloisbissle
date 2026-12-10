namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt16 {
    public static ValueInt16 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetInt16(ordinal);
            return new ValueInt16(value);
        }
    }
    public bool IsNull => false;
    public readonly short Value;

    public ValueInt16(short value) {
        this.Value = value;
    }
}

public readonly struct ValueInt16Q {
    public static ValueInt16Q Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt16Q(default);
        } else {
            var value = sqlDataReader.GetInt16(ordinal);
            return new ValueInt16Q(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly short? Value;

    public ValueInt16Q(short? value) {
        this.Value = value;
    }
}
