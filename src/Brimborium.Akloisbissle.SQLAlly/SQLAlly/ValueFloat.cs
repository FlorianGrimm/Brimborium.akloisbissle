namespace Brimborium.Akloisbissle.SQLAlly; 

public readonly struct ValueFloat {
    public static ValueFloat Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetFloat(ordinal);
            return new ValueFloat(value);
        }
    }
    public bool IsNull => false;
    public readonly float Value;

    public ValueFloat(float value) {
        this.Value = value;
    }
}

public readonly struct ValueFloatQ {
    public static ValueFloatQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueFloatQ(default);
        } else {
            var value = sqlDataReader.GetFloat(ordinal);
            return new ValueFloatQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly float? Value;

    public ValueFloatQ(float? value) {
        this.Value = value;
    }
}
