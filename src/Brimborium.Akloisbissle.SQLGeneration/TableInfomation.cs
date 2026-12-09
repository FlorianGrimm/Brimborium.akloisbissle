using Microsoft.SqlServer.Management.Smo;

namespace Brimborium.Akloisbissle.SQLGeneration;

public record TableInfomation(
    Table Table,
    List<string> ListIndexColumn,
    List<Column> listAll,
    List<Column> ListInPrimaryKey,
    List<Column> ListData,
    List<Column> ListPKAndData,
    List<Column> listIgnored
    ) {
    public string QName => $"[{this.Table.Schema}].[{this.Table.Name}]";

    public static TableInfomation Build(Table table) {
        var listIndexColumn = GetTablePKColumns(table);

        List<Column> listAll = new(table.Columns);
        List<Column> listInPrimaryKey = new();
        List<Column> listData = new();
        List<Column> listPKAndData = new();
        List<Column> listIgnored = new();
        foreach (var column in listAll) {
            if (listIndexColumn.Contains(column.Name)) {
                listInPrimaryKey.Add(column);
                listPKAndData.Add(column);
            } else if ((column.Computed)
                || (SqlDataType.Timestamp == column.DataType.SqlDataType)) {
                listIgnored.Add(column);
            } else {
                listData.Add(column);
                listPKAndData.Add(column);
            }
        }

        return new TableInfomation(
            table,
            listIndexColumn,
            listAll,
            listInPrimaryKey,
            listData,
            listPKAndData,
            listIgnored
            );
    }

    public static List<string> GetTablePKColumns(Table table) {
        List<string> listIndexColumn = new();
        foreach (var tableIndex in table.Indexes) {
            if (IndexKeyType.DriPrimaryKey == tableIndex.IndexKeyType) {
                listIndexColumn.AddRange(
                    tableIndex.IndexedColumns.ToList()
                        .OrderBy(column => column.ID)
                        .Select(column => column.Name));
                return listIndexColumn;
            }
        }
        return listIndexColumn;
    }
}
