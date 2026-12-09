namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateTimeOffset {
    public static ValueDateTimeOffset Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateTimeOffset(true, default);
        } else {
            var value = sqlDataReader.GetDateTimeOffset(ordinal);
            return new ValueDateTimeOffset(false, value);
        }
    }

    public readonly bool IsNull;
    private readonly DateTimeOffset _Value;

    public ValueDateTimeOffset(
        bool isNull,
        DateTimeOffset value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public DateTimeOffset Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public DateTimeOffset? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
