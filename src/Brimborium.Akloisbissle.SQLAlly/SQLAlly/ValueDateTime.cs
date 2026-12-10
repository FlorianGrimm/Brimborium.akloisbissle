namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateTime {
    public static ValueDateTime Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetDateTime(ordinal);
            return new ValueDateTime(value);
        }
    }
    public bool IsNull => false;
    public readonly DateTime Value;

    public ValueDateTime(DateTime value) {
        this.Value = value;
    }
}

public readonly struct ValueDateTimeQ {
    public static ValueDateTimeQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateTimeQ(default);
        } else {
            var value = sqlDataReader.GetDateTime(ordinal);
            return new ValueDateTimeQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly DateTime? Value;

    public ValueDateTimeQ(DateTime? value) {
        this.Value = value;
    }
}
