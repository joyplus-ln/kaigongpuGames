// 碎片拼图 · Puzzle Piece Gallery · JigsawBoard.VerifyBoard
// 先比较摆放数量，数量相同后才按每个坐标检查应摆的拼块。
internal bool VerifyBoard()
{
    Dictionary<Vector2Int, JigsawPuzzlePiece> current = CurrentLayout();

    // Check whether the amount of pieces in the layout are equal.
    // If not it can't be correct.
    if (current.Count != _correctLayout.Count)
        return false;

    // Check the position of every piece and make sure it matches the original.
    foreach (var positionPiecePair in current)
        if (_correctLayout[positionPiecePair.Key] != positionPiecePair.Value)
            return false;

    return true;
}
