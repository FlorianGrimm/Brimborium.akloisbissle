namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueBoolean {
    public static ValueBoolean Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueBoolean(true, default);
        } else {
            var value = sqlDataReader.GetBoolean(ordinal);
            return new ValueBoolean(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly bool _Value;

    public ValueBoolean(
        bool isNull,
        bool value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public bool Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public bool? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}

