using Microsoft.Data.SqlClient.Server;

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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueBit definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueChar definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueDate definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueDateTime definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueDateTime2 definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueDateTimeOffset definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueDecimal definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueFloat definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueImage definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueInt definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueJson definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueMoney definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueNChar definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueNVarChar definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueReal definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueSmallDateTime definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueSmallInt definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueSmallMoney definition,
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

        /*
         SqlMetaData[] schema =
[
    new SqlMetaData("Id", SqlDbType.Int),
    new SqlMetaData("Name", SqlDbType.NVarChar, 100)
];

var record = new SqlDataRecord(schema);
record.SetInt32(0, 1);
record.SetString(1, "Ada");

         */

        public Microsoft.Data.SqlClient.SqlParameter AddParameter(
            AKBValueStructured definition,
            List<SqlDataRecord> value) {
            var sqlParameter = definition.CreateParameter();
            sqlParameter.Value = value;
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueTime definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueRowVersion definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueTinyInt definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueUdt definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueUniqueIdentifier definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueVarChar definition,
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
        public Microsoft.Data.SqlClient.SqlParameter AddParameterQ(
            AKBValueXml definition,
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