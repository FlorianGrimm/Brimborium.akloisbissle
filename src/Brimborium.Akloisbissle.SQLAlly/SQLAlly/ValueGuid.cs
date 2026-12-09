namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueGuid {
    public static ValueGuid Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueGuid(true, Guid.Empty);
        } else {
            var value = sqlDataReader.GetGuid(ordinal);
            return new ValueGuid(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly Guid _Value;

    public ValueGuid(
        bool isNull,
        Guid value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public Guid Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public Guid? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
