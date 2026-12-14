namespace Brimborium.Akloisbissle.SQLGeneration;

/// <summary>
/// Contains information that organizes column metadata for a collection.
/// </summary>
/// <remarks>Provides lists of primary-key, data, read-write, and read-only columns.</remarks>
/// <param name="ListAllColumn">The complete list of column information.</param>
public record AKBCollectionInfomation(
    AKBSqlName Name,
    List<AKBNameTypeInformation> ListAllColumn
    ) {
    public List<AKBNameTypeInformation> ListInPrimaryKey => this.ListAllColumn.Where(column => column.IsInPrimaryKey).OrderBy(column => column.PrimaryKeyIndex).ToList();
    public List<AKBNameTypeInformation> ListData => this.ListAllColumn.Where(column => !column.IsInPrimaryKey).ToList();
    public List<AKBNameTypeInformation> ListReadWrite => this.ListAllColumn.Where(column => !column.IsInPrimaryKey && !column.IsReadOnly).ToList();
    public List<AKBNameTypeInformation> ListReadonly => this.ListAllColumn.Where(column => column.IsReadOnly).ToList();
}

/// <summary>
/// Contains table metadata organized by primary key, data, read-write, and read-only columns.
/// </summary>
/// <param name="Name">The name of the table.</param>
/// <param name="ListIndexColumn">The indexed columns that comprise the table's primary key.</param>
/// <param name="ListAllColumn">All columns in the table.</param>
public record AKBTableBaseInfomation(
    AKBSqlName Name,
    List<IndexedColumn> ListIndexColumn,
    List<AKBNameTypeInformation> ListAllColumn
    ) : AKBCollectionInfomation(
        Name,
        ListAllColumn
    ) {
    public static List<AKBNameTypeInformation> GetColumnInformationList(Table table) {
        List<Column> listAllColumn = new(table.Columns);
        List<IndexedColumn> listIndexColumn = GetTablePKColumns(table);
        return GetColumnInformationList(listAllColumn, listIndexColumn);
    }

    public static List<AKBNameTypeInformation> GetColumnInformationList(
        List<Column> listAllColumn,
        List<IndexedColumn> listIndexColumn
        ) {
        Dictionary<string, int> dictPrimaryKeyIndex = getDictPrimaryKeyIndex(listAllColumn, listIndexColumn);
        static Dictionary<string, int> getDictPrimaryKeyIndex(
            List<Column> listAllColumn,
            List<IndexedColumn> listIndexColumn) {
            Dictionary<string, int> dictPrimaryKeyIndex = new();

            foreach (var indexedColumn in listIndexColumn) {
                dictPrimaryKeyIndex.Add(indexedColumn.Name, indexedColumn.ID);
            }

            return dictPrimaryKeyIndex;
        }

        return convertListColumnInformation(listAllColumn, dictPrimaryKeyIndex);
        static List<AKBNameTypeInformation> convertListColumnInformation(
            List<Column> listAllColumn,
            Dictionary<string, int> dictPrimaryKeyIndex) {
            List<AKBNameTypeInformation> listColumnInformation = new(listAllColumn.Count);
            foreach (var column in listAllColumn) {
                var primaryKeyIndex = dictPrimaryKeyIndex.TryGetValue(column.Name, out var index) ? index : -1;
                var columnInformation = column.ToColumnInformation(primaryKeyIndex);
                listColumnInformation.Add(columnInformation);
            }
            return listColumnInformation;
        }
    }

    public static List<IndexedColumn> GetTablePKColumns(TableViewTableTypeBase table) {
        List<IndexedColumn> listIndexColumn = new();
        foreach (var tableIndex in table.Indexes) {
            if (IndexKeyType.DriPrimaryKey == tableIndex.IndexKeyType) {
                listIndexColumn.AddRange(
                    tableIndex.IndexedColumns
                        .OrderBy(column => column.ID)
                        );
                return listIndexColumn;
            }
        }
        return listIndexColumn;
    }
}

/// <summary>
/// Contains table metadata organized by primary key, data, read-write, and read-only columns.
/// </summary>
/// <param name="Name">The name of the table.</param>
/// <param name="ListIndexColumn">The indexed columns that comprise the table's primary key.</param>
/// <param name="ListAllColumn">All columns in the table.</param>
/// <param name="Table">The table associated with the information.</param>
public record AKBTableInfomation(
    AKBSqlName Name,
    List<IndexedColumn> ListIndexColumn,
    List<AKBNameTypeInformation> ListAllColumn,
    Table Table
    ) : AKBTableBaseInfomation(
        Name,
        ListIndexColumn,
        ListAllColumn
    ) {
    public static AKBTableInfomation Build(Table table) {
        AKBSqlName name = AKBSqlName.ForTable(table);
        List<IndexedColumn> listIndexColumn = GetTablePKColumns(table);
        List<Column> listColumn = new(table.Columns);
        var listAllColumn = GetColumnInformationList(listColumn, listIndexColumn);
        return new AKBTableInfomation(name, listIndexColumn, listAllColumn, table);
    }
}

public record AKBUserDefinedTableInfomation(
    AKBSqlName Name,
    List<IndexedColumn> ListIndexColumn,
    List<AKBNameTypeInformation> ListAllColumn,
    UserDefinedTableType TableType
    ) : AKBTableBaseInfomation(
        Name,
        ListIndexColumn,
        ListAllColumn
    ) {
    public static AKBUserDefinedTableInfomation Build(UserDefinedTableType tableType) {
        AKBSqlName name = AKBSqlName.ForTableType(tableType);
        List<IndexedColumn> listIndexColumn = GetTablePKColumns(tableType);
        List<Column> listColumn = new(tableType.Columns);
        var listAllColumn = GetColumnInformationList(listColumn, listIndexColumn);
        return new AKBUserDefinedTableInfomation(name, listIndexColumn, listAllColumn, tableType);
    }
}

/// <summary>
/// Contains a view and the information for all of its columns.
/// </summary>
/// <param name="View">The view associated with the column information.</param>
/// <param name="ListAll">The column information entries for the view.</param>
public record AKBViewInfomation(
    AKBSqlName Name,
    List<AKBNameTypeInformation> ListAll,
    View View
    ) : AKBCollectionInfomation(
        Name,
        ListAll
    ) {
    public static AKBViewInfomation Build(View view) {
        AKBSqlName name = AKBSqlName.ForView(view);
        //List<IndexedColumn> listIndexColumn = GetTablePKColumns(view);
        List<Column> listColumn = new(view.Columns);
        var listAllColumn = GetColumnInformationList(listColumn);
        return new AKBViewInfomation(name, listAllColumn, view);
    }

    public static List<AKBNameTypeInformation> GetColumnInformationList(
    List<Column> listAllColumn
    ) {
        List<AKBNameTypeInformation> listParameterInformation = new(listAllColumn.Count);
        foreach (var column in listAllColumn) {
            var columnInformation = column.ToColumnInformation(-1);
            listParameterInformation.Add(columnInformation);
        }
        return listParameterInformation;
    }

}

/// <summary>
/// Provides information about a stored procedure and its associated name and type information of the parameters.
/// </summary>
/// <param name="Name">The name associated with the stored procedure.</param>
/// <param name="ListAll">The name and type information associated with the stored procedure parameters.</param>
/// <param name="StoredProcedure">The stored procedure definition.</param>
public record AKBStoredProcedureParameterInformation(
    AKBSqlName Name,
    List<AKBNameTypeInformation> ListAll,
    StoredProcedure StoredProcedure
    ) : AKBCollectionInfomation(
        Name,
        ListAll
    ) {
    public static AKBStoredProcedureParameterInformation Build(StoredProcedure storedProcedure) {
        AKBSqlName name = AKBSqlName.ForStoredProcedure(storedProcedure);
        List<StoredProcedureParameter> listStoredProcedureParameter = new(storedProcedure.Parameters);
        var listAllParameter = GetColumnInformationList(listStoredProcedureParameter);
        return new AKBStoredProcedureParameterInformation(name, listAllParameter, storedProcedure);
    }

    public static List<AKBNameTypeInformation> GetColumnInformationList(
        List<StoredProcedureParameter> listAllColumn
        ) {
        List<AKBNameTypeInformation> listParameterInformation = new(listAllColumn.Count);
        foreach (var parameter in listAllColumn) {
            var columnInformation = parameter.ToParameterInformation();
            listParameterInformation.Add(columnInformation);
        }
        return listParameterInformation;
    }
}