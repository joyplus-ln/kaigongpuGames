// 箭头逃离 · Arrow Grid Workshop · Arrow.CanEscape
// 见到空引用表示越出棋盘，遇到占用格时返回失败，已走过的格子仍保留在路径里。
public bool CanEscape(out List<GridCell> gridPath)
{
    gridPath = new List<GridCell>();

    GridCell head = placedCells[0];

    Vector2Int pos = head.gridPos;
    int safety = 0;
    while (safety++ < 10000)
    {
        pos += arrowDirection;
        GridCell next = levelManager.gridManager.GetCell(pos);
        if (next == null) return true;
        gridPath.Add(next);
        if (next.IsOccupied()) return false;
    }

    return false;
}
