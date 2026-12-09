namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueString {
    public static ValueString Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueString(true, string.Empty);
        } else {
            var value = sqlDataReader.GetString(ordinal);
            return new ValueString(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly string _Value;

    public ValueString(
        bool isNull,
        string value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public string Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public string? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
