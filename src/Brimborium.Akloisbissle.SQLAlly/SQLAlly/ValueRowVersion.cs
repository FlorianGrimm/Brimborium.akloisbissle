namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueRowVersion {
    public static ValueRowVersion Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueRowVersion(true, 0);
        } else {
            byte[] buffer = new byte[8];
            sqlDataReader.GetBytes(ordinal, 0, buffer, 0, buffer.Length);
            var value = ConverterRowVersion.ConvertRowVersionBytesToULong(buffer);
            return new ValueRowVersion(false, value);
        }
    }

    public readonly bool IsNull;
    private readonly ulong _Value;

    public ValueRowVersion(
        bool isNull,
        ulong value) {
        this.IsNull = isNull;
        this._Value = value;
    }

    public ulong Value {
        get {
            if (this.IsNull) {
                throw new DBNullException("Value is null");
            } else {
                return this._Value;
            }
        }
    }

    public ulong? ValueQ {
        get {
            if (this.IsNull) {
                return null;
            } else {
                return this._Value;
            }
        }
    }
}