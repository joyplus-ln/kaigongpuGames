// Gem Sorting Puzzle · 拼豆排序 · BoardManager.GetConnectedBlocksOfSameColor
// 以队列逐层扩展四个边向及四个对角方向，空格、已归位及不同颜色的宝石不会纳入。
private List<Block> GetConnectedBlocksOfSameColor(Block start)
{
    var result = new List<Block>();
    if (_blockGrid == null) return result;

    int rows = _blockGrid.GetLength(0);
    int cols = _blockGrid.GetLength(1);
    int targetColor = start.ColorIndex;

    var visited = new bool[rows, cols];
    var queue = new Queue<(int r, int c)>();
    queue.Enqueue((start.Row, start.Column));

    // 8 directions: 4 sides + 4 diagonals
    int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
    int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

    while (queue.Count > 0)
    {
        var (r, c) = queue.Dequeue();
        if (r < 0 || r >= rows || c < 0 || c >= cols || visited[r, c]) continue;

        var b = _blockGrid[r, c];
        if (b == null || b.IsCollapsed || b.ColorIndex != targetColor) continue;

        visited[r, c] = true;
        result.Add(b);

        for (int i = 0; i < 8; i++)
            queue.Enqueue((r + dr[i], c + dc[i]));
    }

    return result;
}
