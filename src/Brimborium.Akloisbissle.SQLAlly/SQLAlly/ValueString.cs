namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueString {
    public static ValueString Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var value = sqlDataReader.GetString(ordinal);
            return new ValueString(value);
        }
    }
    public bool IsNull => false;
    private readonly string? _Value;
    public string Value => this._Value ?? throw new InvalidOperationException("Value is not initialized");

    public ValueString(string value) {
        ArgumentNullException.ThrowIfNull(value);
        this._Value = value;
    }
}

public readonly struct ValueStringQ {
    public static ValueStringQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueStringQ(default);
        } else {
            var value = sqlDataReader.GetString(ordinal);
            return new ValueStringQ(value);
        }
    }
    public bool IsNull => this.Value is null;
    public readonly string? Value;

    public ValueStringQ(string? value) {
        this.Value = value;
    }
}
