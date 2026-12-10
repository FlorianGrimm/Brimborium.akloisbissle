namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDecimal {
    public static ValueDecimal Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetDecimal(ordinal);
            return new ValueDecimal(value);
        }
    }
    public bool IsNull => false;
    public readonly decimal Value;

    public ValueDecimal(decimal value) {
        this.Value = value;
    }
}

public readonly struct ValueDecimalQ {
    public static ValueDecimalQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDecimalQ(default);
        } else {
            var value = sqlDataReader.GetDecimal(ordinal);
            return new ValueDecimalQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly decimal? Value;

    public ValueDecimalQ(decimal? value) {
        this.Value = value;
    }
}
