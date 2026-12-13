namespace Brimborium.Akloisbissle.SQLAlly;

public static class AKBSqlDataRecordExtension {
    extension(Microsoft.Data.SqlClient.Server.SqlDataRecord sqlDataRecord) {
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueBigInt definition,
            long value) {
            sqlDataRecord.SetInt64(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueBigIntQ definition,
            long? value) {
            if (value is { } v) {
                sqlDataRecord.SetInt64(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueBit definition,
            bool value) {
            sqlDataRecord.SetBoolean(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueBitQ definition,
            bool? value) {
            if (value is { } v) {
                sqlDataRecord.SetBoolean(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueChar definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueCharQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDate definition,
            DateOnly value) {
            sqlDataRecord.SetDateTime(definition.Ordinal, value.ToDateTime(TimeOnly.MinValue));
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateQ definition,
            DateOnly? value) {
            if (value is { } v) {
                sqlDataRecord.SetDateTime(definition.Ordinal, v.ToDateTime(TimeOnly.MinValue));
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTime definition,
            DateTime value) {
            sqlDataRecord.SetDateTime(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTimeQ definition,
            DateTime? value) {
            if (value is { } v) {
                sqlDataRecord.SetDateTime(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTime2 definition,
            DateTime value) {
            sqlDataRecord.SetDateTime(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTime2Q definition,
            DateTime? value) {
            if (value is { } v) {
                sqlDataRecord.SetDateTime(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTimeOffset definition,
            DateTimeOffset value) {
            sqlDataRecord.SetDateTimeOffset(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDateTimeOffsetQ definition,
            DateTimeOffset? value) {
            if (value is { } v) {
                sqlDataRecord.SetDateTimeOffset(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDecimal definition,
            decimal value) {
            sqlDataRecord.SetDecimal(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueDecimalQ definition,
            decimal? value) {
            if (value is { } v) {
                sqlDataRecord.SetDecimal(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueFloat definition,
            float value) {
            sqlDataRecord.SetFloat(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueFloatQ definition,
            float? value) {
            if (value is { } v) {
                sqlDataRecord.SetFloat(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueImage definition,
            byte[] value) {
            sqlDataRecord.SetValue(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueImageQ definition,
            byte[]? value) {
            if (value is { } v) {
                sqlDataRecord.SetValue(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueInt definition,
            int value) {
            sqlDataRecord.SetInt32(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueIntQ definition,
            int? value) {
            if (value is { } v) {
                sqlDataRecord.SetInt32(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueJson definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueJsonQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueMoney definition,
            decimal value) {
            sqlDataRecord.SetDecimal(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueMoneyQ definition,
            decimal? value) {
            if (value is { } v) {
                sqlDataRecord.SetDecimal(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueNChar definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueNCharQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueNVarChar definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueNVarCharQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueReal definition,
            decimal value) {
            sqlDataRecord.SetValue(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueRealQ definition,
            decimal? value) {
            if (value is { } v) {
                sqlDataRecord.SetValue(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallDateTime definition,
            DateTime value) {
            sqlDataRecord.SetDateTime(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallDateTimeQ definition,
            DateTime? value) {
            if (value is { } v) {
                sqlDataRecord.SetDateTime(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallInt definition,
            short value) {
            sqlDataRecord.SetInt16(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallIntQ definition,
            short? value) {
            if (value is { } v) {
                sqlDataRecord.SetInt16(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallMoney definition,
            decimal value) {
            sqlDataRecord.SetDecimal(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueSmallMoneyQ definition,
            decimal? value) {
            if (value is { } v) {
                sqlDataRecord.SetDecimal(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueTime definition,
            TimeOnly value) {
            sqlDataRecord.SetTimeSpan(definition.Ordinal, value.ToTimeSpan());
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueTimeQ definition,
            TimeOnly? value) {
            if (value is { } v) {
                sqlDataRecord.SetTimeSpan(definition.Ordinal, v.ToTimeSpan());
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueRowVersion definition,
            long value) {
            var buffer = ConverterRowVersion.ConvertRowVersionBytesFromLong(value);
            sqlDataRecord.SetValue(definition.Ordinal, buffer);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueRowVersionQ definition,
            long? value) {
            if (value is { } v) {
                var buffer = ConverterRowVersion.ConvertRowVersionBytesFromLong(v);
                sqlDataRecord.SetValue(definition.Ordinal, buffer);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueTinyInt definition,
            byte value) {
            sqlDataRecord.SetByte(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueTinyIntQ definition,
            byte? value) {
            if (value is { } v) {
                sqlDataRecord.SetByte(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueUniqueIdentifier definition,
            Guid value) {
            sqlDataRecord.SetGuid(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueUniqueIdentifierQ definition,
            Guid? value) {
            if (value is { } v) {
                sqlDataRecord.SetGuid(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueVarChar definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueVarCharQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }

        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueXml definition,
            string value) {
            sqlDataRecord.SetString(definition.Ordinal, value);
            return sqlDataRecord;
        }
        public Microsoft.Data.SqlClient.Server.SqlDataRecord Set(
            AKBValueXmlQ definition,
            string? value) {
            if (value is { } v) {
                sqlDataRecord.SetString(definition.Ordinal, v);
            } else {
                sqlDataRecord.SetDBNull(definition.Ordinal);
            }
            return sqlDataRecord;
        }
    }
}
