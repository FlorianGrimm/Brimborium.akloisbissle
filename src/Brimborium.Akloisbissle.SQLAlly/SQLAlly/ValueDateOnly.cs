namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateOnly {
    public static ValueDateOnly Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateOnly(true, 0);
        } else {
            // unsure must be tested
            var value = sqlDataReader.GetDateTime(ordinal);
            DateOnly dateOnly = DateOnly.FromDateTime(value);
            return new ValueDateOnly(false, dateOnly);
        }
    }
    public readonly bool IsNull;
    private readonly DateOnly _Value;

    public ValueDateOnly(
        bool isNull,
        DateOnly value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public DateOnly Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public DateOnly? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }

}
