namespace Brimborium.Akloisbissle.SQLGeneration;
/// <summary>
/// Describes a database column and its SQL type and schema metadata
/// </summary>
/// <param name="Name">The column name.</param>
/// <param name="SqlDataTypeCode">The SQL data type declaration.</param>
/// <param name="IsNullable">A value indicating whether the column allows null values.</param>
/// <param name="PrimaryKeyIndex">The column's index in the primary key, or a value indicating that it is not part of the primary key.</param>
/// <param name="Ordinal">The column's ordinal position. (0 based)</param>
/// <param name="SqlDataType">The parsed SQL data type.</param>
/// <param name="MaximumLength">The maximum length of the column.</param>
/// <param name="NumericPrecision">The numeric precision of the column.</param>
/// <param name="NumericScale">The numeric scale of the column.</param>
public record AKBNameTypeInformation(
    string Name,
    string SqlDataTypeCode,
    bool IsNullable,
    bool IsReadOnly,
    int PrimaryKeyIndex,
    int Ordinal,
    SqlDataType SqlDataType,
    int MaximumLength,
    int NumericPrecision,
    int NumericScale
    ) : IAKBDataTypeInformation {
    public bool IsInPrimaryKey => 0 <= this.PrimaryKeyIndex;
    public bool IsData => this.PrimaryKeyIndex < 0;
    public bool CanInsert => this.PrimaryKeyIndex < 0 && !this.IsReadOnly;
    public bool CanUpdate => this.PrimaryKeyIndex < 0 && !this.IsReadOnly;
    public bool CanRead => !this.IsReadOnly;
    public string NullOrNotNull => this.IsNullable ? "NULL" : "NOT NULL";
    public string SqlDataTypeCodeNullOrNotNull => $"{this.SqlDataTypeCode} {this.NullOrNotNull}";
}

/// <summary>
/// Describes a database column and its SQL type and schema metadata
/// </summary>
/// <param name="Name">The column name.</param>
/// <param name="SqlDataTypeCode">The SQL data type declaration.</param>
/// <param name="IsNullable">A value indicating whether the column allows null values.</param>
/// <param name="PrimaryKeyIndex">The column's index in the primary key, or a value indicating that it is not part of the primary key.</param>
/// <param name="Ordinal">The column's ordinal position. (0 based)</param>
/// <param name="SqlDataType">The parsed SQL data type.</param>
/// <param name="MaximumLength">The maximum length of the column.</param>
/// <param name="NumericPrecision">The numeric precision of the column.</param>
/// <param name="NumericScale">The numeric scale of the column.</param>
/// <param name="Column">The associated column metadata, if available.</param>
public record AKBColumnInformation(
    string Name,
    string SqlDataTypeCode,
    bool IsNullable,
    bool IsReadOnly,
    int PrimaryKeyIndex,
    int Ordinal,
    SqlDataType SqlDataType,
    int MaximumLength,
    int NumericPrecision,
    int NumericScale,
    Column? Column
    ) : AKBNameTypeInformation(
    Name,
    SqlDataTypeCode,
    IsNullable,
    IsReadOnly,
    PrimaryKeyIndex,
    Ordinal,
    SqlDataType,
    MaximumLength,
    NumericPrecision,
    NumericScale
    );

/// <summary>
/// Describes a database column and its SQL type and schema metadata
/// </summary>
/// <param name="Name">The column name.</param>
/// <param name="SqlDataTypeCode">The SQL data type declaration.</param>
/// <param name="IsNullable">A value indicating whether the column allows null values.</param>
/// <param name="PrimaryKeyIndex">The column's index in the primary key, or a value indicating that it is not part of the primary key.</param>
/// <param name="Ordinal">The column's ordinal position. (0 based)</param>
/// <param name="SqlDataType">The parsed SQL data type.</param>
/// <param name="MaximumLength">The maximum length of the column.</param>
/// <param name="NumericPrecision">The numeric precision of the column.</param>
/// <param name="NumericScale">The numeric scale of the column.</param>
/// <param name="Parameter">The associated parameter metadata, if available.</param>
public record AKBParameterInformation(
    string Name,
    string SqlDataTypeCode,
    bool IsNullable,
    bool IsReadOnly,
    int PrimaryKeyIndex,
    int Ordinal,
    SqlDataType SqlDataType,
    int MaximumLength,
    int NumericPrecision,
    int NumericScale,
    Parameter? Parameter
   ) : AKBNameTypeInformation(
    Name,
    SqlDataTypeCode,
    IsNullable,
    IsReadOnly,
    PrimaryKeyIndex,
    Ordinal,
    SqlDataType,
    MaximumLength,
    NumericPrecision,
    NumericScale
    );

public static partial class AKBNameTypeInformationExtension {
    extension(Column column) {
        public AKBColumnInformation ToColumnInformation(
            int primaryKeyIndex
            ) {
            var dataType = column.DataType;
            return new AKBColumnInformation(
                Name: column.Name,
                SqlDataTypeCode: AKBDataTypeExtension.ConvertToSQL(
                    sqlDataType: column.DataType.SqlDataType,
                    maximumLength: column.DataType.MaximumLength),
                IsNullable: column.Nullable,
                IsReadOnly: column.Computed || (SqlDataType.Timestamp == column.DataType.SqlDataType),
                PrimaryKeyIndex: -1,
                Ordinal: column.ID - 1,
                SqlDataType: dataType.SqlDataType,
                MaximumLength: dataType.MaximumLength,
                NumericPrecision: dataType.NumericPrecision,
                NumericScale: dataType.NumericScale,
                Column: column
                );
        }
    }

    extension(Parameter parameter) {
        public AKBParameterInformation ToParameterInformation(
            ) {
            var dataType = parameter.DataType;
            return new AKBParameterInformation(
                Name: parameter.Name,
                SqlDataTypeCode: AKBDataTypeExtension.ConvertToSQL(
                    sqlDataType: parameter.DataType.SqlDataType,
                    maximumLength: parameter.DataType.MaximumLength),
                IsNullable: true,
                IsReadOnly: false,
                PrimaryKeyIndex: -1,
                Ordinal: parameter.ID - 1,
                SqlDataType: dataType.SqlDataType,
                MaximumLength: dataType.MaximumLength,
                NumericPrecision: dataType.NumericPrecision,
                NumericScale: dataType.NumericScale,
                Parameter: parameter
                );
        }
    }

    extension(StoredProcedureParameter parameter) {
        public AKBParameterInformation ToParameterInformation(
            int primaryKeyIndex
            ) {
            var dataType = parameter.DataType;
            return new AKBParameterInformation(
                Name: parameter.Name,
                SqlDataTypeCode: AKBDataTypeExtension.ConvertToSQL(
                    sqlDataType: parameter.DataType.SqlDataType,
                    maximumLength: parameter.DataType.MaximumLength),
                IsNullable: true,
                IsReadOnly: false,
                PrimaryKeyIndex: -1,
                Ordinal: parameter.ID - 1,
                SqlDataType: dataType.SqlDataType,
                MaximumLength: dataType.MaximumLength,
                NumericPrecision: dataType.NumericPrecision,
                NumericScale: dataType.NumericScale,
                Parameter: parameter
                );
        }
    }
}