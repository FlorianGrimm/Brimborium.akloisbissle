namespace Brimborium.Akloisbissle.SQLGeneration;

public record MergeInfomation(
    AKBTableInfomation TableInfomation,
    List<MapColumnResolved> ListInPrimaryKey,
    List<MapColumnResolved> ListData,
    List<MapColumnResolved> ListPKAndData,
    List<MapColumnResolved> ListMapColumn,
    MapColumnResolved? FilterColumn
    ) {

    public static MergeInfomation Build(
        AKBTableInfomation tableInfomation,
        string filterName,
        List<AKBMapColumn> listMapColumn
        ) {
        List<MapColumnResolved> listMapColumnResolved = new(listMapColumn.Count);
        Dictionary<string, MapColumnResolved> mapPKAndDataResolved = new(tableInfomation.ListReadWrite.Count);
        {
            Dictionary<string, AKBNameTypeInformation> mapPKAndData = new(tableInfomation.ListReadWrite.Count);
            foreach (var column in tableInfomation.ListReadWrite) {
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
                    throw new IndexOutOfRangeException($"MergeInfomation.Build.DstColumnName {mapColumn.DstColumnName} not found in table {tableInfomation.Name.QName}");
                }
            }
        }
        List<MapColumnResolved> listInPrimaryKey = listMapColumnResolved.Where(c=>c.DstColumn.IsInPrimaryKey).ToList();
        List<MapColumnResolved> listData = listMapColumnResolved.Where(c => !c.DstColumn.IsInPrimaryKey).ToList();
        List<MapColumnResolved> listPKAndData = listMapColumnResolved;

        var filter = listMapColumnResolved.SingleOrDefault(c => c.DstColumnName == filterName);

        return new MergeInfomation(
            tableInfomation,
            listInPrimaryKey,
            listData,
            listPKAndData,
            listMapColumnResolved,
            filter
        );
    }
}