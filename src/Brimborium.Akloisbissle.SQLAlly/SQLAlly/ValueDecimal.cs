namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDecimal {
    public static ValueDecimal Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDecimal(true, default);
        } else {
            var value = sqlDataReader.GetDecimal(ordinal);
            return new ValueDecimal(false, value);
        }
    }

    public readonly bool IsNull;
    private readonly decimal _Value;

    public ValueDecimal(
        bool isNull,
        decimal value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public decimal Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public decimal? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
