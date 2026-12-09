namespace Brimborium.Akloisbissle.SQLAlly; 

public readonly struct ValueFloat {
    public static ValueFloat Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueFloat(true, default);
        } else {
            var value = sqlDataReader.GetFloat(ordinal);
            return new ValueFloat(false, value);
        }
    }
    public readonly bool IsNull;
    private readonly float _Value;

    public ValueFloat(
        bool isNull,
        float value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public float Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public float? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}
