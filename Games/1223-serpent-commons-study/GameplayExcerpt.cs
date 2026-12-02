// Serpent Commons · 蛇蛇路径 · GridManager.IsCellValidForPath
// 方向限制取自离开的格子，颜色限制取自进入的格子。
private bool IsCellValidForPath(CellData cell, CellData previousCell)
{
    //Current cell must enabled
    if (!currentLevel.GridData.IsEnabled(cell.position.x, cell.position.y))
        return false;

    // Must have a tile
    if (!cell.HasTile())
        return false;

    // Must be adjacent to previous cell
    if (!IsAdjacent(cell, previousCell))
        return false;

    // Cannot walk on broken fragile tiles (count == 0)
    if (cell.tileFragileCount == 0)
        return false;

    // Can not be snake parts or ice block
    if (cell.contentType == CellContentType.SnakeHead ||
        cell.contentType == CellContentType.SnakeBody ||
        cell.contentType == CellContentType.SnakeTail)
        return false;

    // Check directional constraint from PREVIOUS cell (where we're coming FROM)
    if (previousCell.tileDirection != TileDirection.None)
    {
        // Calculate what direction we're moving
        Vector2Int moveDir = cell.position - previousCell.position;
        TileDirection requiredDirection = GetDirectionFromVector(moveDir);

        // Previous cell must allow movement in this direction
        if (previousCell.tileDirection != requiredDirection)
        {
            return false;
        }
    }

    // Check puzzle color constraint on CURRENT cell (where we're moving TO)
    if (cell.puzzleColor != PuzzleColor.None)
    {
        // Cell has a color requirement - must match selected snake's color
        if (selectedSnake == null || selectedSnake.PuzzleColor != cell.puzzleColor)
        {
            return false;
        }
    }



    return true;
}
