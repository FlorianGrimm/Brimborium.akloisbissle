namespace Brimborium.Akloisbissle.SQLGeneration;

public record AKBDataTypeInformation(
    SqlDataType SqlDataType,
    int MaximumLength,
    bool IsNullable
    //int NumericPrecision
    //int NumericScale
    //AKBSqlName? UdtName
    ) : IAKBDataTypeInformation;

public interface IAKBDataTypeInformation {
    public SqlDataType SqlDataType { get; }
    public int MaximumLength { get; }
    public bool IsNullable { get; }
    //public int NumericPrecision { get; }
    //public int NumericScale { get; }
}

public static class AKBDataTypeExtension {
    public static string ConvertToSQL(
        SqlDataType sqlDataType, 
        int maximumLength) {
        var result = sqlDataType switch {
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
            SqlDataType.NVarChar => $"nvarchar({maximumLength})",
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
            SqlDataType.VarChar => $"varchar({maximumLength})",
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

    extension(IAKBDataTypeInformation typeInformation) {
        public string ConvertToSQL() 
            => ConvertToSQL(
                typeInformation.SqlDataType, 
                typeInformation.MaximumLength);

        public string ConvertToSQL(
            bool isNullable
        ) {
            var dataTypeSQL = typeInformation.ConvertToSQL();
            if (isNullable) {
                return $"{dataTypeSQL} NULL";
            } else {
                return $"{dataTypeSQL} NOT NULL";
            }
        }
    }
}