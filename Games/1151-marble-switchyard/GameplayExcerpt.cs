// Marble Switchyard（滚球轨道） · Board.CheckComplete
// 新木块的入口方向必须和上一块的出口相反，另一条路径决定接下来往哪走。
private bool CheckComplete()
{
    Tile cursor = startTile;
    var outPath = cursor.p.paths[0];
    pathTiles.Add(cursor);

    while (true)
    {
        var nextTile = GetTile(cursor.position + GetPathVector(outPath));
        if (nextTile == null || nextTile.p.paths.Length == 0) return false;

        bool match = false;
        Tile.Path newOutpath = Tile.Path.Down;

        foreach (var path in nextTile.p.paths)
        {
            if (GetPathVector(path) + GetPathVector(outPath) == Vector3.zero)
            {
                match = true;
            }
            else
            {
                newOutpath = path;
            }
        }

        outPath = newOutpath;
        cursor = nextTile;
        pathTiles.Add(cursor);

        if (match == false) return false;
        else if (nextTile == goalTile) return true;
    }
}
