namespace Brimborium.Akloisbissle.SQLGeneration;

public record MergeInfomation(
    AKBTableInfomation TableInfomation,
    List<MapColumnResolved> ListInPrimaryKey,
    List<MapColumnResolved> ListData,
    List<MapColumnResolved> ListPKAndData,
    List<MapColumnResolved> ListMapColumn,
    //List<MapColumnResolved> ListIndexColumn,
    MapColumnResolved? FilterColumn
    ) {

    public static MergeInfomation Build(
        AKBTableInfomation tableInfomation,
        string filterName,
        List<AKBMapColumn> listMapColumn
        ) {
#warning HERE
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
#if false
        List<MapColumnResolved> listInPrimaryKey = Resolve(tableInfomation.ListInPrimaryKey, mapPKAndDataResolved);
        List<MapColumnResolved> listData = Resolve(tableInfomation.ListData, mapPKAndDataResolved);
        List<MapColumnResolved> listPKAndData = Resolve(tableInfomation.ListReadWrite, mapPKAndDataResolved);

        List<MapColumnResolved> listIndexColumnResolved = new(tableInfomation.ListIndexColumn.Count);
        {
            foreach (var indexedColumn in tableInfomation.ListIndexColumn) {
                var indexColumnName = indexedColumn.Name;
                if (mapPKAndDataResolved.TryGetValue(indexColumnName, out var mapColumnResolved)) {
                    listIndexColumnResolved.Add(mapColumnResolved);
                } else {
                    throw new IndexOutOfRangeException($"MergeInfomation.Build.indexColumnName {indexColumnName} not found in table {tableInfomation.Name.QName}");
                }
            }
        }
#endif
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
            //listIndexColumnResolved,
            filter
        );

        //static List<MapColumnResolved> Resolve(List<AKBNameTypeInformation> listColumn, Dictionary<string, MapColumnResolved> mapPKAndDataResolved) {
        //    List<MapColumnResolved> result = new(listColumn.Count);
        //    foreach (var column in listColumn) {
        //        if (mapPKAndDataResolved.TryGetValue(column.Name, out var mapColumnResolved)) {
        //            result.Add(mapColumnResolved);
        //        } else {
        //            throw new IndexOutOfRangeException($"MergeInfomation.Build.Resolve Column {column.Name} not found in table");
        //        }
        //    }
        //    return result;
        //}
    }
}