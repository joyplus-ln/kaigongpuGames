// Coilpath Workshop · 箭头与蛇阵 · ArrowLine.CanBeRemove
// 方向来自末端两节点，扫出棋盘即通过，遇到属于另一条线的占用即失败。
public bool CanBeRemove()
{
    if (isExiting || nodes == null || nodes.Count < 2) return false;

    var head = nodes[^1].G;
    var direction = head - nodes[^2].G;
    if (direction == Vector2Int.zero) return false;

    for (var point = head + direction; ; point += direction)
    {
        var dot = FindDotByGrid(point);
        if (!dot) return true;
        if (dot.occupant != null && dot.occupant != this) return false;
    }
}
