// 管道连连看 · Pipe Junction Workshop · Board.OnDragChangedGridTile
// 异色端点会被拒绝，非相邻格无法延长当前路线，拖回已有格则截回该格。
protected override void OnDragChangedGridTile(GridTile gridTile)
{
    if (CurrentPath == null || (gridTile.HasEnd && gridTile.Color != CurrentPath.GridTiles.First().Color))
        return;




    foreach (var p in _completedPaths.Where(path => path.GridTiles.Any(tile => tile == gridTile)).ToList())
    {

        RemovePath(p);
    }

    var gridTiles = CurrentPath.GridTiles.ToList();
    if (gridTiles.Count > 0)
    {
        if ((gridTiles.Last().Coordinate - gridTile.Coordinate).magnitude > 1.1f)
        {
            return;
        }
    }

    var index = gridTiles.IndexOf(gridTile);
    if (index == -1 && !(gridTiles.Count>1 && CurrentPath.Closed))
        CurrentPath.GridTiles = gridTiles.Append(gridTile);
    else if(index!=-1)
        CurrentPath.GridTiles = gridTiles.Take(index + 1);

    var closed = CurrentPath.GridTiles.Count() > 1 && CurrentPath.GridTiles.Last().HasEnd;
    if (!CurrentPath.Closed && closed)
    {
        PlayClipIfCan(_closePathClip);
    }

    CurrentPath.Closed = closed;
}
