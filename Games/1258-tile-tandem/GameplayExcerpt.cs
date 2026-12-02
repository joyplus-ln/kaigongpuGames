// Tile Tandem · 连线搭档 · QuickOneNet.CanConnectAnyPath
// 只向上下左右搜索，允许直接抵达目标牌的位置，其他占用格不能入队。
private static bool CanConnectAnyPath(int startX, int startY, int targetX, int targetY)
{
    // 基础检查
    if (startX == targetX && startY == targetY) return false;

    // 用于记录已访问的节点，防止死循环 (col * row)
    // 使用 bool[,] 或者是 HashSet<int> (key = x * 1000 + y)
    bool[,] visited = new bool[_col, _row];

    Queue<Vector2Int> queue = new Queue<Vector2Int>();
    queue.Enqueue(new Vector2Int(startX, startY));
    visited[startX, startY] = true;

    // 上下左右四个方向
    int[] dirX = { 0, 0, 1, -1 };
    int[] dirY = { 1, -1, 0, 0 };

    while (queue.Count > 0)
    {
        var current = queue.Dequeue();

        // 尝试向四个方向走
        for (int i = 0; i < 4; i++)
        {
            int nextX = current.x + dirX[i];
            int nextY = current.y + dirY[i];

            // 1. 越界检查
            if (nextX < 0 || nextX >= _col || nextY < 0 || nextY >= _row) continue;

            // 2. 如果已经访问过，跳过
            if (visited[nextX, nextY]) continue;

            // 3. 找到目标了！
            if (nextX == targetX && nextY == targetY) return true;

            // 4. 通路检查：只有 Empty 才能走
            // 注意：这里不需要检查 Target 是否 Empty，因为上面第3步已经拦截了
            if (AutoLayoutGameView.Instance.GridStates[nextX, nextY].state == EGridState.Empty)
            {
                visited[nextX, nextY] = true;
                queue.Enqueue(new Vector2Int(nextX, nextY));
            }
        }
    }

    return false;
}
