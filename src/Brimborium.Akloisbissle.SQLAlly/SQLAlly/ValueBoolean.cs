namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueBoolean {
    public static ValueBoolean Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetBoolean(ordinal);
            return new ValueBoolean(value);
        }
    }
    public bool IsNull => false;
    public readonly bool Value;

    public ValueBoolean(bool value) {
        this.Value = value;
    }
}

public readonly struct ValueBooleanQ {
    public static ValueBooleanQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueBooleanQ(default);
        } else {
            var value = sqlDataReader.GetBoolean(ordinal);
            return new ValueBooleanQ(value);
        }
    }
    public bool IsNull => !this.Value.HasValue;
    public readonly bool? Value;

    public ValueBooleanQ(bool? value) {
        this.Value = value;
    }
}

