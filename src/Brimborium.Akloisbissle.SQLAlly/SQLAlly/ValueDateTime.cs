namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDateTime {
    public static ValueDateTime Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDateTime(true, default);
        } else {
            var value = sqlDataReader.GetDateTime(ordinal);
            return new ValueDateTime(false, value);
        }
    }

    public readonly bool IsNull;
    private readonly DateTime _Value;

    public ValueDateTime(
        bool isNull,
        DateTime value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public DateTime Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public DateTime? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
