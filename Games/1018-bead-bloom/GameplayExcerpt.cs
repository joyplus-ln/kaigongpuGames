// Bead Bloom 豆豆开花 · BoardManager.GetConnectedEmptyTilesSameColor
// 从起点按八个方向扩展，只有空着且底色匹配的格子才能加入这一组落点。
private List<Tile> GetConnectedEmptyTilesSameColor(int startR, int startC)
{
    var result = new List<Tile>();
    if (_tileGrid == null) return result;

    int rows = _tileGrid.GetLength(0);
    int cols = _tileGrid.GetLength(1);
    int targetColor = _tileGrid[startR, startC].ColorIndex;

    var visited = new bool[rows, cols];
    var queue = new Queue<(int r, int c)>();
    queue.Enqueue((startR, startC));

    // 8 directions: 4 sides + 4 diagonals
    int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
    int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

    while (queue.Count > 0)
    {
        var (r, c) = queue.Dequeue();
        if (r < 0 || r >= rows || c < 0 || c >= cols || visited[r, c]) continue;

        var tile = _tileGrid[r, c];
        if (tile == null || !tile.IsEmpty || tile.ColorIndex != targetColor) continue;

        visited[r, c] = true;
        result.Add(tile);

        for (int i = 0; i < 8; i++)
            queue.Enqueue((r + dr[i], c + dc[i]));
    }

    return result;
}
