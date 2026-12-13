namespace Brimborium.Akloisbissle.SQLAlly;

public static class ConverterRowVersion {
    #region Convert
    public static long ConvertRowVersionBytesToLong(byte[] rowVersionBytes) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            return 0;
        }
        return (long)rowVersionBytes[7]
            | (long)rowVersionBytes[6] << 8
            | (long)rowVersionBytes[5] << 16
            | (long)rowVersionBytes[4] << 24
            | (long)rowVersionBytes[3] << 32
            | (long)rowVersionBytes[2] << 40
            | (long)rowVersionBytes[1] << 48
            | (long)rowVersionBytes[0] << 56;
    }

    public static byte[] ConvertRowVersionBytesFromLong(long rowVersionBytesToLong) {
        var result =
            new byte[8] {
            (byte)(rowVersionBytesToLong >> 56),
            (byte)(rowVersionBytesToLong >> 48),
            (byte)(rowVersionBytesToLong >> 40),
            (byte)(rowVersionBytesToLong >> 32),
            (byte)(rowVersionBytesToLong >> 24),
            (byte)(rowVersionBytesToLong >> 16),
            (byte)(rowVersionBytesToLong >> 8),
            (byte)(rowVersionBytesToLong >> 0)
        };
        System.Diagnostics.Debug.Assert(ConditionRowVersionBytesLength(result));
        return result;
    }

    public static long ConvertRowVersionLongFromString(string rowVersionString) {
        if (!ConditionRowVersionStringLength(rowVersionString)) {
            return 0;
        }
        if (long.TryParse(rowVersionString, System.Globalization.NumberStyles.HexNumber, null, out long result)) {
            return result;
        } else {
            return 0;
        }
    }

    public static string ConvertRowVersionLongToString(long rowVersionLong) {
        return rowVersionLong.ToString("X16");
    }

    public static string ConvertRowVersionBytesToString(byte[] rowVersionBytes) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            return string.Empty;
        }
        char[] arrChar = new char[16];
        arrChar[0] = HexDigits[(rowVersionBytes[0] >> 4) & 0x0F];
        arrChar[1] = HexDigits[(rowVersionBytes[0] >> 0) & 0x0F];

        arrChar[2] = HexDigits[(rowVersionBytes[1] >> 4) & 0x0F];
        arrChar[3] = HexDigits[(rowVersionBytes[1] >> 0) & 0x0F];

        arrChar[4] = HexDigits[(rowVersionBytes[2] >> 4) & 0x0F];
        arrChar[5] = HexDigits[(rowVersionBytes[2] >> 0) & 0x0F];

        arrChar[6] = HexDigits[(rowVersionBytes[3] >> 4) & 0x0F];
        arrChar[7] = HexDigits[(rowVersionBytes[3] >> 0) & 0x0F];

        arrChar[8] = HexDigits[(rowVersionBytes[4] >> 4) & 0x0F];
        arrChar[9] = HexDigits[(rowVersionBytes[4] >> 0) & 0x0F];

        arrChar[10] = HexDigits[(rowVersionBytes[5] >> 4) & 0x0F];
        arrChar[11] = HexDigits[(rowVersionBytes[5] >> 0) & 0x0F];

        arrChar[12] = HexDigits[(rowVersionBytes[6] >> 4) & 0x0F];
        arrChar[13] = HexDigits[(rowVersionBytes[6] >> 0) & 0x0F];

        arrChar[14] = HexDigits[(rowVersionBytes[7] >> 4) & 0x0F];
        arrChar[15] = HexDigits[(rowVersionBytes[7] >> 0) & 0x0F];

        var result = new string(arrChar);
        System.Diagnostics.Debug.Assert(ConditionRowVersionStringLength(result));
        return result;
    }

    public static byte[] ConvertRowVersionBytesFromString(string rowVersionString) {
        byte[] result = CreateEmptyRowVersionBytes();
        if (!ConditionRowVersionStringLength(rowVersionString)) {
            return result;
        }

        var rowVersionSpan = rowVersionString.AsSpan();
        if (
               ParseHexByte(rowVersionSpan.Slice(0, 2), out result[0])
            && ParseHexByte(rowVersionSpan.Slice(2, 2), out result[1])
            && ParseHexByte(rowVersionSpan.Slice(4, 2), out result[2])
            && ParseHexByte(rowVersionSpan.Slice(6, 2), out result[3])
            && ParseHexByte(rowVersionSpan.Slice(8, 2), out result[4])
            && ParseHexByte(rowVersionSpan.Slice(10, 2), out result[5])
            && ParseHexByte(rowVersionSpan.Slice(12, 2), out result[6])
            && ParseHexByte(rowVersionSpan.Slice(14, 2), out result[7])
            ) {
            return result;
        } else {
            return CreateEmptyRowVersionBytes();
        }
    }

    public static string ConvertRowVersionBytesToBase64(byte[] rowVersionBytes) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            return string.Empty;
        }
        var result = System.Convert.ToBase64String(rowVersionBytes);
        System.Diagnostics.Debug.Assert(ConditionRowVersionBase64Length(result));
        return result;
    }

    public static byte[] ConvertRowVersionBytesFromBase64(string rowVersionBase64) {
        if (string.IsNullOrEmpty(rowVersionBase64)) {
            return CreateEmptyRowVersionBytes();
        }
        if (!ConditionRowVersionBase64Length(rowVersionBase64)) {
            return CreateEmptyRowVersionBytes();
        }
        var result = System.Convert.FromBase64String(rowVersionBase64);
        System.Diagnostics.Debug.Assert(ConditionRowVersionBytesLength(result));
        return result;
    }

    #endregion
    #region TryConvert

    public static bool TryConvertRowVersionBytesToLong(byte[] rowVersionBytes, out long result) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            result = 0;
            return false;
        }
        result = (long)rowVersionBytes[7]
            | (long)rowVersionBytes[6] << 8
            | (long)rowVersionBytes[5] << 16
            | (long)rowVersionBytes[4] << 24
            | (long)rowVersionBytes[3] << 32
            | (long)rowVersionBytes[2] << 40
            | (long)rowVersionBytes[1] << 48
            | (long)rowVersionBytes[0] << 56;
        return true;
    }

    public static bool TryConvertRowVersionBytesFromLong(long rowVersionBytesToLong, out byte[] result) {
        result = new byte[8] {
            (byte)(rowVersionBytesToLong >> 56),
            (byte)(rowVersionBytesToLong >> 48),
            (byte)(rowVersionBytesToLong >> 40),
            (byte)(rowVersionBytesToLong >> 32),
            (byte)(rowVersionBytesToLong >> 24),
            (byte)(rowVersionBytesToLong >> 16),
            (byte)(rowVersionBytesToLong >> 8),
            (byte)(rowVersionBytesToLong >> 0)
        };
        return true;
    }

    public static bool TryConvertRowVersionLongFromString(string rowVersionString, out long result) {
        if (string.IsNullOrEmpty(rowVersionString)) {
            result = 0;
            return true;
        }
        if (!ConditionRowVersionStringLength(rowVersionString)) {
            result = 0;
            return false;
        }
        if (ulong.TryParse(rowVersionString, System.Globalization.NumberStyles.HexNumber, null, out var resultULong)) {
            result=(long)resultULong;
            return true;
        } else {
            result = 0;
            return false;
        }
    }

    public static bool TryConvertRowVersionLongToString(long rowVersionLong, out string result) {
        result = ((ulong)rowVersionLong).ToString("X16");
        return true;
    }

    public static bool TryConvertRowVersionBytesToString(byte[] rowVersionBytes, out string result) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            result = string.Empty;
            return false;
        }
        char[] arrChar = new char[16];
        arrChar[0] = HexDigits[(rowVersionBytes[0] >> 4) & 0x0F];
        arrChar[1] = HexDigits[(rowVersionBytes[0] >> 0) & 0x0F];

        arrChar[2] = HexDigits[(rowVersionBytes[1] >> 4) & 0x0F];
        arrChar[3] = HexDigits[(rowVersionBytes[1] >> 0) & 0x0F];

        arrChar[4] = HexDigits[(rowVersionBytes[2] >> 4) & 0x0F];
        arrChar[5] = HexDigits[(rowVersionBytes[2] >> 0) & 0x0F];

        arrChar[6] = HexDigits[(rowVersionBytes[3] >> 4) & 0x0F];
        arrChar[7] = HexDigits[(rowVersionBytes[3] >> 0) & 0x0F];

        arrChar[8] = HexDigits[(rowVersionBytes[4] >> 4) & 0x0F];
        arrChar[9] = HexDigits[(rowVersionBytes[4] >> 0) & 0x0F];

        arrChar[10] = HexDigits[(rowVersionBytes[5] >> 4) & 0x0F];
        arrChar[11] = HexDigits[(rowVersionBytes[5] >> 0) & 0x0F];

        arrChar[12] = HexDigits[(rowVersionBytes[6] >> 4) & 0x0F];
        arrChar[13] = HexDigits[(rowVersionBytes[6] >> 0) & 0x0F];

        arrChar[14] = HexDigits[(rowVersionBytes[7] >> 4) & 0x0F];
        arrChar[15] = HexDigits[(rowVersionBytes[7] >> 0) & 0x0F];

        result = new string(arrChar);
        System.Diagnostics.Debug.Assert(ConditionRowVersionStringLength(result));
        return true;
    }

    public static bool TryConvertRowVersionBytesFromString(string rowVersionString, out byte[] result) {
        result = CreateEmptyRowVersionBytes();
        if (!ConditionRowVersionStringLength(rowVersionString)) {
            return false;
        }

        var rowVersionSpan = rowVersionString.AsSpan();
        if (ParseHexByte(rowVersionSpan.Slice(0, 2), out result[0])
            && ParseHexByte(rowVersionSpan.Slice(2, 2), out result[1])
            && ParseHexByte(rowVersionSpan.Slice(4, 2), out result[2])
            && ParseHexByte(rowVersionSpan.Slice(6, 2), out result[3])
            && ParseHexByte(rowVersionSpan.Slice(8, 2), out result[4])
            && ParseHexByte(rowVersionSpan.Slice(10, 2), out result[5])
            && ParseHexByte(rowVersionSpan.Slice(12, 2), out result[6])
            && ParseHexByte(rowVersionSpan.Slice(14, 2), out result[7])
            ) {
            return true;
        } else {
            result = CreateEmptyRowVersionBytes();
            return false;
        }
    }

    public static bool TryConvertRowVersionBytesToBase64(byte[] rowVersionBytes, out string result) {
        if (!ConditionRowVersionBytesLength(rowVersionBytes)) {
            result = string.Empty;
            return false;
        } else {
            result = System.Convert.ToBase64String(rowVersionBytes);
            System.Diagnostics.Debug.Assert(ConditionRowVersionBase64Length(result));
            return true;
        }
    }

    public static bool TryConvertRowVersionBytesFromBase64(string rowVersionBase64, out byte[] result) {
        if (!ConditionRowVersionBase64Length(rowVersionBase64)) {
            result = CreateEmptyRowVersionBytes();
            return false;
        } else {
            result = System.Convert.FromBase64String(rowVersionBase64);
            System.Diagnostics.Debug.Assert(ConditionRowVersionBytesLength(result));
            return true;
        }
    }
    #endregion
    #region ally
    public static bool ConditionRowVersionBytesLength(byte[] rowVersionBytes)
        => 8 == rowVersionBytes.Length;

    public static bool ConditionRowVersionBase64Length(string rowVersionString)
        => 12 == rowVersionString.Length;

    public static bool ConditionRowVersionStringLength(string rowVersionString)
        => 16 == rowVersionString.Length;

    public static byte[] CreateEmptyRowVersionBytes()
        => new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };

    private static readonly string HexDigits = "0123456789ABCDEF";

    private static bool ParseHexByte(ReadOnlySpan<char> text, out byte value) {
        var b0 = ParseHexHalfByte(text[0]);
        var b1 = ParseHexHalfByte(text[1]);
        if (b0 == 16 || b1 == 16) {
            value = 0;
            return false;
        } else {
            value = (byte)((b0 << 4) | b1);
            return true;
        }

        static byte ParseHexHalfByte(char hex) {
            return hex switch {
                '0' => 0,
                '1' => 1,
                '2' => 2,
                '3' => 3,
                '4' => 4,
                '5' => 5,
                '6' => 6,
                '7' => 7,
                '8' => 8,
                '9' => 9,
                'A' or 'a' => 10,
                'B' or 'b' => 11,
                'C' or 'c' => 12,
                'D' or 'd' => 13,
                'E' or 'e' => 14,
                'F' or 'f' => 15,
                _ => 16
            };
        }
    }
    #endregion
}
