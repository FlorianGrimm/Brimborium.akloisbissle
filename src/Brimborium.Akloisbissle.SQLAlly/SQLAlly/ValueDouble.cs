namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueDouble {
    public static ValueDouble Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueDouble(true, default);
        } else {
            var value = sqlDataReader.GetDouble(ordinal);
            return new ValueDouble(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly double _Value;

    public ValueDouble(
        bool isNull,
        double value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public double Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public double? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
