namespace Brimborium.Akloisbissle.SQLAlly;

public readonly struct ValueBytes {
    public static ValueBytes Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            throw new DBNullException("Value is null");
        } else {
            var length = sqlDataReader.GetBytes(ordinal, 0, null, 0, 0);
            var value = new byte[length];
            int startIndex = 0;
            while(startIndex < length) {
                var bytesRead = (int)sqlDataReader.GetBytes(ordinal, startIndex, value, startIndex, (int)(length - startIndex));
                startIndex += bytesRead;
            }
            return new ValueBytes(value);
        }
    }
    public bool IsNull => false;
    public readonly byte[] Value;

    public ValueBytes(byte[] value) {
        this.Value = value;
    }
}

public readonly struct ValueBytesQ {
    public static ValueBytesQ Read(Microsoft.Data.SqlClient.SqlDataReader sqlDataReader, int ordinal) {
        if (sqlDataReader.IsDBNull(ordinal)) {
            return new ValueBytesQ(default);
        } else {
            var length = sqlDataReader.GetBytes(ordinal, 0, null, 0, 0);
            var value = new byte[length];
            int startIndex = 0;
            while(startIndex < length) {
                var bytesRead = (int)sqlDataReader.GetBytes(ordinal, startIndex, value, startIndex, (int)(length - startIndex));
                startIndex += bytesRead;
            }
            return new ValueBytesQ(value);
        }
    }
    public bool IsNull => this.Value == null;
    public readonly byte[]? Value;

    public ValueBytesQ(byte[]? value) {
        this.Value = value;
    }
}

