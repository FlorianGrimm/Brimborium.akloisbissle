namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueTimeOnly {
    public static ValueTimeOnly Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetTimeSpan(ordinal);
            TimeOnly timeOnly = TimeOnly.FromTimeSpan(value);
            return new ValueTimeOnly(timeOnly);
        }
    }
    public bool IsNull => false;
    public readonly TimeOnly Value;

    public ValueTimeOnly(TimeOnly value) {
        this.Value = value;
    }
}

public readonly struct ValueTimeOnlyQ {
    public static ValueTimeOnlyQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueTimeOnlyQ(default);
        } else {
            var value = sqlDataReader.GetTimeSpan(ordinal);
            TimeOnly timeOnly = TimeOnly.FromTimeSpan(value);
            return new ValueTimeOnlyQ(timeOnly);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly TimeOnly? Value;

    public ValueTimeOnlyQ(TimeOnly? value) {
        this.Value = value;
    }
}
