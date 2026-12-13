namespace Brimborium.Akloisbissle.SQLAlly;

public static class AKBSqlCommandExtension {
    extension(Microsoft.Data.SqlClient.SqlCommand sqlCommand) {
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueBigInt definition,
            long value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueBigIntQ definition,
            long? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueBit definition,
            bool value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueBitQ definition,
            bool? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueChar definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueCharQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDate definition,
            DateOnly value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateQ definition,
            DateOnly? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTime definition,
            DateTime value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTimeQ definition,
            DateTime? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTime2 definition,
            DateTime value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTime2Q definition,
            DateTime? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTimeOffset definition,
            DateTimeOffset value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDateTimeOffsetQ definition,
            DateTimeOffset? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDecimal definition,
            decimal value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueDecimalQ definition,
            decimal? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueFloat definition,
            float value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueFloatQ definition,
            float? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueImage definition,
            byte[] value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueImageQ definition,
            byte[]? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueInt definition,
            int value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueIntQ definition,
            int? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueJson definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueJsonQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueMoney definition,
            decimal value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueMoneyQ definition,
            decimal? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueNChar definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueNCharQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueNVarChar definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueNVarCharQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueReal definition,
            decimal value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueRealQ definition,
            decimal? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallDateTime definition,
            DateTime value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallDateTimeQ definition,
            DateTime? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallInt definition,
            short value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallIntQ definition,
            short? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallMoney definition,
            decimal value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueSmallMoneyQ definition,
            decimal? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueStructured definition,
            List<SqlDataRecord> value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueStructured definition,
            AKBListSqlDataRecord value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value.ListRecord;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueTime definition,
            TimeOnly value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueTimeQ definition,
            TimeOnly? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueRowVersion definition,
            byte[] value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueRowVersionQ definition,
            byte[]? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueTinyInt definition,
            byte value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueTinyIntQ definition,
            byte? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        /*
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueUdt definition,
            long value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueUdtQ definition,
            long? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        */
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueUniqueIdentifier definition,
            Guid value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueUniqueIdentifierQ definition,
            Guid? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueVarChar definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueVarCharQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueXml definition,
            string value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueXmlQ definition,
            string? value) {
            var sqlParameter = definition.CreateParameter();
            if (value is { } v) {
                sqlParameter.Value = v;
            } else {
                sqlParameter.Value = System.DBNull.Value;
            }
            sqlCommand.Parameters.Add(sqlParameter);
            return sqlParameter;
        }
    }
}