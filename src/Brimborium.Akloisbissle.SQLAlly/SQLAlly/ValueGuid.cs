namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueGuid {
    public static ValueGuid Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetGuid(ordinal);
            return new ValueGuid(value);
        }
    }
    public bool IsNull => false;
    public readonly Guid Value;

    public ValueGuid(Guid value) {
        this.Value = value;
    }
}

public readonly struct ValueGuidQ {
    public static ValueGuidQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueGuidQ(default);
        } else {
            var value = sqlDataReader.GetGuid(ordinal);
            return new ValueGuidQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly Guid? Value;

    public ValueGuidQ(Guid? value) {
        this.Value = value;
    }
}
