// Hexa Puzzle · 六边形镶嵌 · Piece.CompleteMoveToBoard
// 根据本次匹配的格子逐一标记占用和记录坐标，再检查胜利条件并增加步数。
private void CompleteMoveToBoard()
{
    status = Status.OnBoard;
    transform.SetParent(MonoUtils.instance.piecesTransform);

    foreach(var tile in matches)
    {
        tile.hasCover = true;
        boardPositions.Add(tile.position);
    }

    UpdateTileBoardPosition();

    TileRegion.instance.CheckGameComplete();
    UpdatePiece();
    Utils.IncreaseNumMoves(GameState.chosenWorld, GameState.chosenLevel);
}
