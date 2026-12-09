using Microsoft.SqlServer.Management.Smo;

namespace Brimborium.Akloisbissle.SQLGeneration;

public record MergeInfomation(
    Table Table,
    List<MapColumnResolved> ListInPrimaryKey,
    List<MapColumnResolved> ListData,
    List<MapColumnResolved> ListPKAndData,
    List<MapColumnResolved> ListMapColumn,
    List<MapColumnResolved> ListIndexColumn,
    MapColumnResolved? FilterColumn
    ) {
    public string QName => $"[{this.Table.Schema}].[{this.Table.Name}]";

    public static MergeInfomation Build(
        TableInfomation tableInfomation,
        string filterName,
        List<MapColumn> listMapColumn
        ) {

        List<MapColumnResolved> listMapColumnResolved = new(listMapColumn.Count);
        Dictionary<string, MapColumnResolved> mapPKAndDataResolved = new(tableInfomation.ListPKAndData.Count);
        {
            Dictionary<string, Column> mapPKAndData = new(tableInfomation.ListPKAndData.Count);
            foreach (var column in tableInfomation.ListPKAndData) {
                mapPKAndData.Add(column.Name, column);
            }

            foreach (var mapColumn in listMapColumn) {
                if (mapPKAndData.TryGetValue(mapColumn.DstColumnName, out var dstColumn)) {
                    var mapColumnResolved = new MapColumnResolved(
                        mapColumn.SrcColumnName,
                        mapColumn.SrcColumnExpressionInsert,
                        mapColumn.SrcColumnExpressionUpdate,
                        mapColumn.DstColumnName,
                        dstColumn
                    );
                    listMapColumnResolved.Add(mapColumnResolved);
                    mapPKAndDataResolved.Add(mapColumn.DstColumnName, mapColumnResolved);
                } else {
                    throw new IndexOutOfRangeException($"Column {mapColumn.DstColumnName} not found in table {tableInfomation.QName}");
                }
            }
        }
        List<MapColumnResolved> listInPrimaryKey = Resolve(tableInfomation.ListInPrimaryKey, mapPKAndDataResolved);
        List<MapColumnResolved> listData = Resolve(tableInfomation.ListData, mapPKAndDataResolved);
        List<MapColumnResolved> listPKAndData = Resolve(tableInfomation.ListPKAndData, mapPKAndDataResolved);

        List<MapColumnResolved> listIndexColumnResolved = new(tableInfomation.ListIndexColumn.Count);
        {
            foreach (var indexColumnName in tableInfomation.ListIndexColumn) {
                if (mapPKAndDataResolved.TryGetValue(indexColumnName, out var mapColumnResolved)) {
                    listIndexColumnResolved.Add(mapColumnResolved);
                } else {
                    throw new IndexOutOfRangeException($"Column {indexColumnName} not found in table {tableInfomation.QName}");
                }
            }
        }
        var filter = listMapColumnResolved.SingleOrDefault(c => c.DstColumnName == filterName);

        return new MergeInfomation(
            tableInfomation.Table,
            listInPrimaryKey,
            listData,
            listPKAndData,
            listMapColumnResolved,
            listIndexColumnResolved,
            filter
        );


        static List<MapColumnResolved> Resolve(List<Column> listColumn, Dictionary<string, MapColumnResolved> mapPKAndDataResolved) {
            List<MapColumnResolved> result = new(listColumn.Count);
            foreach (var column in listColumn) {
                if (mapPKAndDataResolved.TryGetValue(column.Name, out var mapColumnResolved)) {
                    result.Add(mapColumnResolved);
                } else {
                    throw new IndexOutOfRangeException($"Column {column.Name} not found in table");
                }
            }
            return result;
        }
    }
}