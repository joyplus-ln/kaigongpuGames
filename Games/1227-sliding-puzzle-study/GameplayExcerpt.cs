// Sliding Puzzle Workshop · 滑动拼图 · SlideTileController.MoveTile
// 打乱棋盘的移动不会触发玩家首次移动事件，用户第一次成功移动才触发。
private void MoveTile(SlideTile tile, SlideTile emptyTile = null)
{
    Vector2Int? dir;
    if (emptyTile == null)
    {
        dir = GetEmptyDirection(tile.GridCoords);
        if (dir.HasValue)
            emptyTile = _tileGrid.GetValue(tile.GridCoords + dir.Value);
    }
    else
    {
        dir = emptyTile.GridCoords - tile.GridCoords;
    }

    if (!dir.HasValue || emptyTile == null)
    {
        tile.DragInput.SetRayCast(true);
        return;
    }

    bool userMove = !_isScrambling;
    if (userMove && !_userMoveStarted)
    {
        _userMoveStarted = true;
        onFirstMove?.Invoke();
    }

    _tileGrid.SwapValues(tile.GridCoords, tile.GridCoords + dir.Value);
    emptyTile.GridCoords -= dir.Value;
    tile.GridCoords += dir.Value;

    Vector2 clampedAnchoredPosition = tile.DragInput.InitialAnchoredPosition;
    clampedAnchoredPosition += new Vector2(dir.Value.x, dir.Value.y * -1) * _tileMoveAmount;

    // Makes sure that the tiles stay inside the board, by clamping.
    clampedAnchoredPosition.x = Mathf.Clamp(clampedAnchoredPosition.x, _tileMinPos.x, _tileMaxPos.x);
    clampedAnchoredPosition.y = Mathf.Clamp(clampedAnchoredPosition.y, _tileMinPos.y, _tileMaxPos.y);

    // Moves and animates the tile to the new position.
    StartCoroutine(TileMoveAnimation(tile, clampedAnchoredPosition, userMove));
}
