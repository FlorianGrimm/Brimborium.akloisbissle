namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt16 {
    public static ValueInt16 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt16(true, 0);
        } else {
            var value = sqlDataReader.GetInt16(ordinal);
            return new ValueInt16(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly short _Value;

    public ValueInt16(
        bool isNull,
        short value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public short Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public short? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
