namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueTimeOnly {
    public static ValueTimeOnly Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueTimeOnly(true, 0);
        } else {
            // unsure must be tested
            var value = sqlDataReader.GetDateTime(ordinal);
            TimeOnly timeOnly = TimeOnly.FromDateTime(value);
            return new ValueTimeOnly(false, timeOnly);
        }
    }
    public readonly bool IsNull;
    private readonly TimeOnly _Value;

    public ValueTimeOnly(
        bool isNull,
        TimeOnly value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public TimeOnly Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public int? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }

}
