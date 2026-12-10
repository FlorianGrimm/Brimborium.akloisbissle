namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateOnly {
    public static ValueDateOnly Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            // unsure must be tested
            var value = sqlDataReader.GetDateTime(ordinal);
            DateOnly dateOnly = DateOnly.FromDateTime(value);
            return new ValueDateOnly(dateOnly);
        }
    }
    public bool IsNull => false;
    public readonly DateOnly Value;

    public ValueDateOnly(DateOnly value) {
        this.Value = value;
    }
}

public readonly struct ValueDateOnlyQ {
    public static ValueDateOnlyQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateOnlyQ(default);
        } else {
            // unsure must be tested
            var value = sqlDataReader.GetDateTime(ordinal);
            DateOnly dateOnly = DateOnly.FromDateTime(value);
            return new ValueDateOnlyQ(dateOnly);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly DateOnly? Value;

    public ValueDateOnlyQ(DateOnly? value) {
        this.Value = value;
    }
}
