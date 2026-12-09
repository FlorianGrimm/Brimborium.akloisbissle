using Microsoft.SqlServer.Management.Smo;

namespace Brimborium.Akloisbissle.SQLGeneration;

public static class DataTypeExtension {
    extension(Microsoft.SqlServer.Management.Smo.DataType dataType) {
        public string ConvertToSQL() {
            var sqldt = dataType.SqlDataType;
            var result = sqldt switch {
                SqlDataType.BigInt => "bigint",
                SqlDataType.Binary => "binary",
                SqlDataType.Bit => "bit",
                SqlDataType.Char => "char",
                SqlDataType.DateTime => "datetime",
                SqlDataType.Decimal => "decimal",
                SqlDataType.Numeric => "numeric",
                SqlDataType.Float => "float",
                SqlDataType.Geography => "geography",
                SqlDataType.Geometry => "geometry",
                SqlDataType.Image => "image",
                SqlDataType.Int => "int",
                SqlDataType.Money => "money",
                SqlDataType.NChar => "nchar",
                SqlDataType.NText => "ntext",
                SqlDataType.NVarChar => $"nvarchar({dataType.MaximumLength})",
                SqlDataType.NVarCharMax => "nvarchar(max)",
                SqlDataType.Real => "real",
                SqlDataType.SmallDateTime => "smalldatetime",
                SqlDataType.SmallInt => "smallint",
                SqlDataType.SmallMoney => "smallmoney",
                SqlDataType.Text => "text",
                SqlDataType.Timestamp => "timestamp",
                SqlDataType.TinyInt => "tinyint",
                SqlDataType.UniqueIdentifier => "uniqueidentifier",
                SqlDataType.UserDefinedDataType => string.Empty,
                SqlDataType.UserDefinedTableType => string.Empty,
                SqlDataType.UserDefinedType => string.Empty,
                SqlDataType.VarBinary => "varbinary",
                SqlDataType.HierarchyId => "hierarchyid",
                SqlDataType.VarBinaryMax => "varbinary",
                SqlDataType.VarChar => $"varchar({dataType.MaximumLength})",
                SqlDataType.VarCharMax => "varchar(MAX)",
                SqlDataType.Variant => "sql_variant",
                SqlDataType.Xml => "",
                SqlDataType.SysName => "sysname",
                SqlDataType.Date => "date",
                SqlDataType.Time => "time",
                SqlDataType.DateTimeOffset => "datetimeoffset",
                SqlDataType.DateTime2 => "datetime2",
                SqlDataType.Json => "json",
                SqlDataType.Vector => "vector",
                _ => string.Empty,
            };
            return result;
        }

        public string ConvertToSQL(
            bool isNullable
        ) {
            var dataTypeSQL = dataType.ConvertToSQL();
            if (isNullable) {
                return $"{dataTypeSQL} NULL";
            } else {
                return $"{dataTypeSQL} NOT NULL";
            }
        }
    }
}