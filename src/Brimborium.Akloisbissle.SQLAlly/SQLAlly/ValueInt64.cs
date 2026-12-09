namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt64 {
    public static ValueInt64 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt64(true, 0);
        } else {
            var value = sqlDataReader.GetInt64(ordinal);
            return new ValueInt64(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly long _Value;

    public ValueInt64(
        bool isNull,
        long value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public long Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public long? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
