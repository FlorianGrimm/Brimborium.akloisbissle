namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDouble {
    public static ValueDouble Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetDouble(ordinal);
            return new ValueDouble(value);
        }
    }
    public bool IsNull => false;
    public readonly double Value;

    public ValueDouble(double value) {
        this.Value = value;
    }
}

public readonly struct ValueDoubleQ {
    public static ValueDoubleQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDoubleQ(default);
        } else {
            var value = sqlDataReader.GetDouble(ordinal);
            return new ValueDoubleQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly double? Value;

    public ValueDoubleQ(double? value) {
        this.Value = value;
    }
}
