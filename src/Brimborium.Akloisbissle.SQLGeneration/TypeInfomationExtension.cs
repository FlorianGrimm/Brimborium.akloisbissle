namespace Brimborium.Akloisbissle.SQLGeneration;

public static class TypeInfomationExtension {
    public static string CSharpNormalizeSchemaName(string schemaName) {
        if (string.IsNullOrEmpty(schemaName)) {
            return "";
        } else if ("dbo" == schemaName) {
            return "";
        } else if (char.IsLower(schemaName[0])) {
            return char.ToUpperInvariant(schemaName[0]) + schemaName.Substring(1);
        } else {
            return schemaName;
        }
    }

    public static string CSharpNormalizeObjectName(string objectName) {
        if (string.IsNullOrEmpty(objectName)) {
            return "";
        } else if (objectName.All(c => !char.IsAsciiLetterLower(c))) {
            return char.ToUpperInvariant(objectName[0]) + objectName.Substring(1).ToUpperInvariant();
        } else if (char.IsLower(objectName[0])) {
            return char.ToUpperInvariant(objectName[0]) + objectName.Substring(1);
        } else {
            return objectName;
        }
    }

    public static string CSharpNormalizeColumnName(string columnName) {
        if (string.IsNullOrEmpty((string)columnName)) {
            return "";
        } else if (Enumerable.All<char>(columnName, (Func<char, bool>)(c => !char.IsAsciiLetterLower(c)))) {
            return char.ToUpperInvariant((char)columnName[0]) + columnName.Substring(1).ToUpperInvariant();
        } else if (char.IsLower((char)columnName[0])) {
            return char.ToUpperInvariant((char)columnName[0]) + columnName.Substring(1);
        } else {
            return columnName;
        }
    }

    public static string CSharpNormalizeParameterName(string parameterName) {
        var parameterName1 = parameterName.StartsWith("@") ? parameterName.Substring(1) : parameterName;
        if (string.IsNullOrEmpty(parameterName1)) {
            return "";
        } else if (parameterName1.All(c => !char.IsAsciiLetterLower(c))) {
            return char.ToUpperInvariant(parameterName1[0]) + parameterName1.Substring(1).ToUpperInvariant();
        } else if (char.IsLower(parameterName1[0])) {
            return char.ToUpperInvariant(parameterName1[0]) + parameterName1.Substring(1);
        } else {
            return parameterName1;
        }
    }

    public static string CSharpNormalizeName(string schemaName, string objectName) {
        var schemaNameNormalize = CSharpNormalizeSchemaName(schemaName);
        var objectNameNormalize = CSharpNormalizeObjectName(objectName);
        if (string.IsNullOrEmpty(schemaName)) {
            return objectNameNormalize;
        } else {
            return $"{schemaNameNormalize}{objectNameNormalize}";
        }
    }

    public static AKBCSharpClassInfomation ToClassInfomation(
        AKBCSharpName name,
        List<AKBNameTypeInformation> listColumn
        ) {
        List<AKBCSharpPropertyInfomation> propertyInfomations = new();
        foreach (var column in listColumn) {
            IAKBCSharpTypeInfomation typeInfomation = column.ConvertToTypeInfomation();
            var columnName = column.Name;
            
            var propertyName = columnName.StartsWith("@")
                ? TypeInfomationExtension.CSharpNormalizeParameterName(columnName) 
                : TypeInfomationExtension.CSharpNormalizeColumnName(columnName);
            var propertyInfomation = new AKBCSharpPropertyInfomation(
                PropertyName: propertyName,
                PropertyType: typeInfomation,
                SQLMember: column
            );
            propertyInfomations.Add(propertyInfomation);
        }
        AKBCSharpClassInfomation result = new(
            Name: name,
            ListProperty: propertyInfomations
        );
        return result;
    }

    // AKBTableInfomation
    extension(AKBTableInfomation tableInfomation) {
        public AKBCSharpClassInfomation BuildClassInfomation(
            string namespaceName,
            string? className = default
            ) {
            string classNameValid = getClassNameValid(tableInfomation, className);
            var csname = AKBCSharpName.Create(
                    namespaceName: namespaceName,
                    name: classNameValid
                );
            var listColumn = tableInfomation.ListAllColumn;
            return ToClassInfomation(csname, listColumn);

            static string getClassNameValid(AKBTableInfomation tableInfomation, string? className) {
                if (string.IsNullOrEmpty(className)) {
                    return CSharpNormalizeName(tableInfomation.Table.Schema, tableInfomation.Table.Name);
                } else {
                    return className;
                }
            }
        }
    }

    // AKBUserDefinedTableInfomation
    extension(AKBUserDefinedTableInfomation tableTypeInfomation) {
        public AKBCSharpClassInfomation BuildClassInfomation(
            string namespaceName,
            string? className = default
            ) {
            string classNameValid = getClassNameValid(tableTypeInfomation, className);
            var csname = AKBCSharpName.Create(
                    namespaceName: namespaceName,
                    name: classNameValid
                );
            var listColumn = tableTypeInfomation.ListAllColumn;
            return ToClassInfomation(csname, listColumn);

            static string getClassNameValid(AKBUserDefinedTableInfomation tableTypeInfomation, string? className) {
                if (string.IsNullOrEmpty(className)) {
                    return CSharpNormalizeName(tableTypeInfomation.TableType.Schema, tableTypeInfomation.TableType.Name);
                } else {
                    return className;
                }
            }
        }
    }

    // AKBViewInfomation

    // AKBStoredProcedureInformation
    extension(AKBStoredProcedureParameterInformation storedProcedureInformation) {
        public AKBCSharpClassInfomation BuildClassInfomation(
            string namespaceName,
            string? className = default
            ) {
            string classNameValid = getClassNameValid(storedProcedureInformation, className);
            var csname = AKBCSharpName.Create(
                    namespaceName: namespaceName,
                    name: classNameValid
                );
            var listColumn = storedProcedureInformation.ListAllColumn;
            return ToClassInfomation(csname, listColumn);

            static string getClassNameValid(AKBStoredProcedureParameterInformation tableTypeInfomation, string? className) {
                if (string.IsNullOrEmpty(className)) {
                    return CSharpNormalizeName(tableTypeInfomation.StoredProcedure.Schema, tableTypeInfomation.StoredProcedure.Name);
                } else {
                    return className;
                }
            }
        }
    }

    extension(Microsoft.SqlServer.Management.Smo.Column column) {
        public IAKBCSharpTypeInfomation ConvertToTypeInfomation() {
            return ConverterTypeInfomation.Instance.GetTypeInfomation(column.DataType.SqlDataType, column.Nullable);
        }
        public IAKBCSharpTypeInfomation GetAKBValueDefinition() {
            return ConverterTypeInfomation.Instance.GetAKBValueDefinition(column.DataType.SqlDataType, column.Nullable);
        }
    }
    extension(AKBNameTypeInformation column) {
        public IAKBCSharpTypeInfomation ConvertToTypeInfomation() {
            return ConverterTypeInfomation.Instance.GetTypeInfomation(column.SqlDataType, column.IsNullable);
        }
        public IAKBCSharpTypeInfomation GetAKBValueDefinition() {
            return ConverterTypeInfomation.Instance.GetAKBValueDefinition(column.SqlDataType, column.IsNullable);
        }
    }
}

// 
public class ConverterTypeInfomation {
    public static ConverterTypeInfomation Instance { get; set; } = GetInstance();
    public static ConverterTypeInfomation GetInstance() {
        ConverterTypeInfomation result = new();

        // Not Nullable
        result.AddTypeMap(SqlDataType.BigInt, false, WellknownTypes.Int64);
        result.AddTypeMap(SqlDataType.Binary, false, WellknownTypes.ByteArray);
        result.AddTypeMap(SqlDataType.Bit, false, WellknownTypes.Boolean);
        result.AddTypeMap(SqlDataType.Char, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Date, false, WellknownTypes.DateOnly);
        result.AddTypeMap(SqlDataType.DateTime, false, WellknownTypes.DateTime);
        result.AddTypeMap(SqlDataType.DateTime2, false, WellknownTypes.DateTime);
        result.AddTypeMap(SqlDataType.DateTimeOffset, false, WellknownTypes.DateTimeOffset);
        result.AddTypeMap(SqlDataType.Decimal, false, WellknownTypes.Decimal);
        result.AddTypeMap(SqlDataType.Float, false, WellknownTypes.Double);
        //result.AddTypeMap(SqlDataType.Geography, false, WellknownTypes.String);
        //result.AddTypeMap(SqlDataType.Geometry, false, WellknownTypes.String);
        //result.AddTypeMap(SqlDataType.HierarchyId, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Image, false, WellknownTypes.ByteArray);
        result.AddTypeMap(SqlDataType.Int, false, WellknownTypes.Int32);
        result.AddTypeMap(SqlDataType.Json, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Money, false, WellknownTypes.Decimal);
        result.AddTypeMap(SqlDataType.NChar, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.NText, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Numeric, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.NVarChar, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.NVarCharMax, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Real, false, WellknownTypes.Float);
        result.AddTypeMap(SqlDataType.SmallDateTime, false, WellknownTypes.DateTime);
        result.AddTypeMap(SqlDataType.SmallInt, false, WellknownTypes.Int16);
        result.AddTypeMap(SqlDataType.SmallMoney, false, WellknownTypes.Decimal);
        result.AddTypeMap(SqlDataType.SysName, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Text, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Time, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Timestamp, false, WellknownTypes.Int64);
        result.AddTypeMap(SqlDataType.TinyInt, false, WellknownTypes.Int8);
        result.AddTypeMap(SqlDataType.UniqueIdentifier, false, WellknownTypes.Guid);
        //result.AddTypeMap(SqlDataType.UserDefinedDataType, false, WellknownTypes.String);
        //result.AddTypeMap(SqlDataType.UserDefinedType, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.VarBinary, false, WellknownTypes.ByteArray);
        result.AddTypeMap(SqlDataType.VarBinaryMax, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.VarChar, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.VarCharMax, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Variant, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Vector, false, WellknownTypes.String);
        result.AddTypeMap(SqlDataType.Xml, false, WellknownTypes.String);

        // Nullable

        result.AddTypeMap(SqlDataType.BigInt, true, WellknownTypes.Int64Q);
        result.AddTypeMap(SqlDataType.Binary, true, WellknownTypes.ByteArrayQ);
        result.AddTypeMap(SqlDataType.Bit, true, WellknownTypes.BooleanQ);
        result.AddTypeMap(SqlDataType.Char, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Date, true, WellknownTypes.DateOnlyQ);
        result.AddTypeMap(SqlDataType.DateTime, true, WellknownTypes.DateTimeQ);
        result.AddTypeMap(SqlDataType.DateTime2, true, WellknownTypes.DateTimeQ);
        result.AddTypeMap(SqlDataType.DateTimeOffset, true, WellknownTypes.DateTimeOffsetQ);
        result.AddTypeMap(SqlDataType.Decimal, true, WellknownTypes.DecimalQ);
        result.AddTypeMap(SqlDataType.Float, true, WellknownTypes.DoubleQ);
        //result.AddTypeMap(SqlDataType.Geography, true, WellknownTypes.StringQ);
        //result.AddTypeMap(SqlDataType.Geometry, true, WellknownTypes.StringQ);
        //result.AddTypeMap(SqlDataType.HierarchyId, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Image, true, WellknownTypes.ByteArrayQ);
        result.AddTypeMap(SqlDataType.Int, true, WellknownTypes.Int32Q);
        result.AddTypeMap(SqlDataType.Json, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Money, true, WellknownTypes.DecimalQ);
        result.AddTypeMap(SqlDataType.NChar, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.NText, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Numeric, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.NVarChar, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.NVarCharMax, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Real, true, WellknownTypes.FloatQ);
        result.AddTypeMap(SqlDataType.SmallDateTime, true, WellknownTypes.DateTimeQ);
        result.AddTypeMap(SqlDataType.SmallInt, true, WellknownTypes.Int16Q);
        result.AddTypeMap(SqlDataType.SmallMoney, true, WellknownTypes.DecimalQ);
        result.AddTypeMap(SqlDataType.SysName, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Text, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Time, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Timestamp, true, WellknownTypes.Int64Q);
        result.AddTypeMap(SqlDataType.TinyInt, true, WellknownTypes.Int8Q);
        result.AddTypeMap(SqlDataType.UniqueIdentifier, true, WellknownTypes.GuidQ);
        //result.AddTypeMap(SqlDataType.UserDefinedDataType, true, WellknownTypes.StringQ);
        //result.AddTypeMap(SqlDataType.UserDefinedType, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.VarBinary, true, WellknownTypes.ByteArrayQ);
        result.AddTypeMap(SqlDataType.VarBinaryMax, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.VarChar, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.VarCharMax, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Variant, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Vector, true, WellknownTypes.StringQ);
        result.AddTypeMap(SqlDataType.Xml, true, WellknownTypes.StringQ);

        // NOT Nullable
        result.AddValueDefinitionMap(SqlDataType.BigInt, false, WellknownTypes.AKBValueBigInt);
        //result.AddValueDefinitionMap(SqlDataType.Binary, false, WellknownTypes.AKBValueBinary);
        result.AddValueDefinitionMap(SqlDataType.Bit, false, WellknownTypes.AKBValueBit);
        result.AddValueDefinitionMap(SqlDataType.Char, false, WellknownTypes.AKBValueChar);
        result.AddValueDefinitionMap(SqlDataType.Date, false, WellknownTypes.AKBValueDate);
        result.AddValueDefinitionMap(SqlDataType.DateTime, false, WellknownTypes.AKBValueDateTime);
        result.AddValueDefinitionMap(SqlDataType.DateTime2, false, WellknownTypes.AKBValueDateTime2);
        result.AddValueDefinitionMap(SqlDataType.DateTimeOffset, false, WellknownTypes.AKBValueDateTimeOffset);
        result.AddValueDefinitionMap(SqlDataType.Decimal, false, WellknownTypes.AKBValueDecimal);
        result.AddValueDefinitionMap(SqlDataType.Float, false, WellknownTypes.AKBValueFloat);
        //result.AddValueDefinitionMap(SqlDataType.Geography, false, WellknownTypes.AKBValueGeography);
        //result.AddValueDefinitionMap(SqlDataType.Geometry, false, WellknownTypes.AKBValueGeometry);
        //result.AddValueDefinitionMap(SqlDataType.HierarchyId, false, WellknownTypes.AKBValueHierarchyId);
        result.AddValueDefinitionMap(SqlDataType.Image, false, WellknownTypes.AKBValueImage);
        result.AddValueDefinitionMap(SqlDataType.Int, false, WellknownTypes.AKBValueInt);
        result.AddValueDefinitionMap(SqlDataType.Json, false, WellknownTypes.AKBValueJson);
        result.AddValueDefinitionMap(SqlDataType.Money, false, WellknownTypes.AKBValueMoney);
        result.AddValueDefinitionMap(SqlDataType.NChar, false, WellknownTypes.AKBValueNChar);
        //result.AddValueDefinitionMap(SqlDataType.NText, false, WellknownTypes.AKBValueNText);
        //result.AddValueDefinitionMap(SqlDataType.Numeric, false, WellknownTypes.AKBValueNumeric);
        result.AddValueDefinitionMap(SqlDataType.NVarChar, false, WellknownTypes.AKBValueNVarChar);
        result.AddValueDefinitionMap(SqlDataType.NVarCharMax, false, WellknownTypes.AKBValueNVarChar);
        result.AddValueDefinitionMap(SqlDataType.Real, false, WellknownTypes.AKBValueReal);
        result.AddValueDefinitionMap(SqlDataType.SmallDateTime, false, WellknownTypes.AKBValueSmallDateTime);
        result.AddValueDefinitionMap(SqlDataType.SmallInt, false, WellknownTypes.AKBValueSmallInt);
        result.AddValueDefinitionMap(SqlDataType.SmallMoney, false, WellknownTypes.AKBValueSmallMoney);
        //result.AddValueDefinitionMap(SqlDataType.SysName, false, WellknownTypes.AKBValueSysName);
        //result.AddValueDefinitionMap(SqlDataType.Text, false, WellknownTypes.AKBValueText);
        result.AddValueDefinitionMap(SqlDataType.Time, false, WellknownTypes.AKBValueTime);
        result.AddValueDefinitionMap(SqlDataType.Timestamp, false, WellknownTypes.AKBValueRowVersion);
        result.AddValueDefinitionMap(SqlDataType.TinyInt, false, WellknownTypes.AKBValueTinyInt);
        result.AddValueDefinitionMap(SqlDataType.UniqueIdentifier, false, WellknownTypes.AKBValueUniqueIdentifier);
        //result.AddValueDefinitionMap(SqlDataType.UserDefinedDataType, false, WellknownTypes.AKBValueUserDefinedDataType);
        //result.AddValueDefinitionMap(SqlDataType.UserDefinedType, false, WellknownTypes.AKBValueUserDefinedType);
        //result.AddValueDefinitionMap(SqlDataType.VarBinary, false, WellknownTypes.AKBValueVarBinary);
        //result.AddValueDefinitionMap(SqlDataType.VarBinaryMax, false, WellknownTypes.AKBValueVarBinary);
        result.AddValueDefinitionMap(SqlDataType.VarChar, false, WellknownTypes.AKBValueVarChar);
        result.AddValueDefinitionMap(SqlDataType.VarCharMax, false, WellknownTypes.AKBValueVarChar);
        //result.AddValueDefinitionMap(SqlDataType.Variant, false, WellknownTypes.AKBValueVariant);
        //result.AddValueDefinitionMap(SqlDataType.Vector, false, WellknownTypes.AKBValueVector);
        result.AddValueDefinitionMap(SqlDataType.Xml, false, WellknownTypes.AKBValueXml);

        // Nullable

        result.AddValueDefinitionMap(SqlDataType.BigInt, true, WellknownTypes.AKBValueBigIntQ);
        //result.AddValueDefinitionMap(SqlDataType.Binary, true, WellknownTypes.AKBValueBinaryQ);
        result.AddValueDefinitionMap(SqlDataType.Bit, true, WellknownTypes.AKBValueBitQ);
        result.AddValueDefinitionMap(SqlDataType.Char, true, WellknownTypes.AKBValueCharQ);
        result.AddValueDefinitionMap(SqlDataType.Date, true, WellknownTypes.AKBValueDateQ);
        result.AddValueDefinitionMap(SqlDataType.DateTime, true, WellknownTypes.AKBValueDateTimeQ);
        result.AddValueDefinitionMap(SqlDataType.DateTime2, true, WellknownTypes.AKBValueDateTime2Q);
        result.AddValueDefinitionMap(SqlDataType.DateTimeOffset, true, WellknownTypes.AKBValueDateTimeOffsetQ);
        result.AddValueDefinitionMap(SqlDataType.Decimal, true, WellknownTypes.AKBValueDecimalQ);
        result.AddValueDefinitionMap(SqlDataType.Float, true, WellknownTypes.AKBValueFloatQ);
        //result.AddValueDefinitionMap(SqlDataType.Geography, true, WellknownTypes.AKBValueGeographyQ);
        //result.AddValueDefinitionMap(SqlDataType.Geometry, true, WellknownTypes.AKBValueGeometryQ);
        //result.AddValueDefinitionMap(SqlDataType.HierarchyId, true, WellknownTypes.AKBValueHierarchyIdQ);
        result.AddValueDefinitionMap(SqlDataType.Image, true, WellknownTypes.AKBValueImageQ);
        result.AddValueDefinitionMap(SqlDataType.Int, true, WellknownTypes.AKBValueIntQ);
        result.AddValueDefinitionMap(SqlDataType.Json, true, WellknownTypes.AKBValueJsonQ);
        result.AddValueDefinitionMap(SqlDataType.Money, true, WellknownTypes.AKBValueMoneyQ);
        result.AddValueDefinitionMap(SqlDataType.NChar, true, WellknownTypes.AKBValueNCharQ);
        //result.AddValueDefinitionMap(SqlDataType.NText, true, WellknownTypes.AKBValueNTextQ);
        //result.AddValueDefinitionMap(SqlDataType.Numeric, true, WellknownTypes.AKBValueNumericQ);
        result.AddValueDefinitionMap(SqlDataType.NVarChar, true, WellknownTypes.AKBValueNVarCharQ);
        result.AddValueDefinitionMap(SqlDataType.NVarCharMax, true, WellknownTypes.AKBValueNVarCharQ);
        result.AddValueDefinitionMap(SqlDataType.Real, true, WellknownTypes.AKBValueRealQ);
        result.AddValueDefinitionMap(SqlDataType.SmallDateTime, true, WellknownTypes.AKBValueSmallDateTimeQ);
        result.AddValueDefinitionMap(SqlDataType.SmallInt, true, WellknownTypes.AKBValueSmallIntQ);
        result.AddValueDefinitionMap(SqlDataType.SmallMoney, true, WellknownTypes.AKBValueSmallMoneyQ);
        //result.AddValueDefinitionMap(SqlDataType.SysName, true, WellknownTypes.AKBValueSysNameQ);
        //result.AddValueDefinitionMap(SqlDataType.Text, true, WellknownTypes.AKBValueTextQ);
        result.AddValueDefinitionMap(SqlDataType.Time, true, WellknownTypes.AKBValueTimeQ);
        result.AddValueDefinitionMap(SqlDataType.Timestamp, true, WellknownTypes.AKBValueRowVersionQ);
        result.AddValueDefinitionMap(SqlDataType.TinyInt, true, WellknownTypes.AKBValueTinyIntQ);
        result.AddValueDefinitionMap(SqlDataType.UniqueIdentifier, true, WellknownTypes.AKBValueUniqueIdentifierQ);
        //result.AddValueDefinitionMap(SqlDataType.UserDefinedDataType, true, WellknownTypes.AKBValueUserDefinedDataTypeQ);
        //result.AddValueDefinitionMap(SqlDataType.UserDefinedType, true, WellknownTypes.AKBValueUserDefinedTypeQ);
        //result.AddValueDefinitionMap(SqlDataType.VarBinary, true, WellknownTypes.AKBValueVarBinaryQ);
        //result.AddValueDefinitionMap(SqlDataType.VarBinaryMax, true, WellknownTypes.AKBValueVarBinaryQ);
        result.AddValueDefinitionMap(SqlDataType.VarChar, true, WellknownTypes.AKBValueVarCharQ);
        result.AddValueDefinitionMap(SqlDataType.VarCharMax, true, WellknownTypes.AKBValueVarCharQ);
        //result.AddValueDefinitionMap(SqlDataType.Variant, true, WellknownTypes.AKBValueVariantQ);
        //result.AddValueDefinitionMap(SqlDataType.Vector, true, WellknownTypes.AKBValueVectorQ);
        result.AddValueDefinitionMap(SqlDataType.Xml, true, WellknownTypes.AKBValueXmlQ);

        //

        return result;
    }
    private readonly Dictionary<(SqlDataType, bool), IAKBCSharpTypeInfomation> _MapSqlDataTypeToTypeInformation = new();
    private readonly Dictionary<(SqlDataType, bool), IAKBCSharpTypeInfomation> _MapSqlDataTypeToValueDefinition = new();
    public ConverterTypeInfomation() { }

    public void AddTypeMap(
        SqlDataType dataType, bool isNullable, IAKBCSharpTypeInfomation typeInfomation
        ) {
        this._MapSqlDataTypeToTypeInformation[(dataType, isNullable)] = typeInfomation;
    }




    public IAKBCSharpTypeInfomation GetTypeInfomation(SqlDataType sqlDataType, bool isNullable) {
        if (sqlDataType == SqlDataType.UserDefinedDataType) {
            throw new NotImplementedException($"UserDefinedDataType is not implemented: {sqlDataType}");
        }

        if (this._MapSqlDataTypeToTypeInformation.TryGetValue((sqlDataType, isNullable), out var result)) {
            return result;
        }

        return WellknownTypes.StringQ;
    }

    public void AddValueDefinitionMap(
        SqlDataType dataType, bool isNullable, IAKBCSharpTypeInfomation typeInfomation
        ) {
        this._MapSqlDataTypeToValueDefinition[(dataType, isNullable)] = typeInfomation;
    }

    public IAKBCSharpTypeInfomation GetAKBValueDefinition(SqlDataType sqlDataType, bool isNullable) {
        //if (sqlDataType == SqlDataType.UserDefinedDataType) {
        //    throw new NotImplementedException($"UserDefinedDataType is not implemented: {dataType.Name}");
        //}

        if (this._MapSqlDataTypeToValueDefinition.TryGetValue((sqlDataType, isNullable), out var result)) {
            return result;
        }

        return WellknownTypes.AKBValueNVarCharQ;
    }
}
