namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueInt32 {
    public static ValueInt32 Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueInt32(true, 0);
        } else {
            var value = sqlDataReader.GetInt32(ordinal);
            return new ValueInt32(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly int _Value;

    public ValueInt32(
        bool isNull,
        int value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public int Value {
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
