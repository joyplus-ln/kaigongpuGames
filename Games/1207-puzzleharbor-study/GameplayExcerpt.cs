// Puzzleharbor Studio · 拼图 · PuzzleBoard.TryApplyGroupMove
// 目标越界、目标格重叠或腾出的格数无法容纳被挤走的拼片时，不提交这次移动。
private bool TryApplyGroupMove(Vector2Int offset)
{
    HashSet<Vector2Int> sourceCells = new HashSet<Vector2Int>();
    HashSet<PuzzlePiece> movingSet = new HashSet<PuzzlePiece>(activeDragGroup);
    Dictionary<PuzzlePiece, Vector2Int> targetByPiece = new Dictionary<PuzzlePiece, Vector2Int>();
    HashSet<Vector2Int> targetCells = new HashSet<Vector2Int>();

    for (int i = 0; i < activeDragGroup.Count; i++)
    {
        PuzzlePiece piece = activeDragGroup[i];
        Vector2Int sourceCell = dragStartCells[piece];
        Vector2Int targetCell = sourceCell + offset;

        if (!IsInsideGrid(targetCell) || !targetCells.Add(targetCell))
        {
            return false;
        }

        sourceCells.Add(sourceCell);
        targetByPiece[piece] = targetCell;
    }

    List<PuzzlePiece> displaced = new List<PuzzlePiece>();
    foreach (Vector2Int targetCell in targetCells)
    {
        if (occupancy.TryGetValue(targetCell, out PuzzlePiece occupant) && !movingSet.Contains(occupant))
        {
            displaced.Add(occupant);
        }
    }

    List<Vector2Int> freeSourceCells = new List<Vector2Int>();
    foreach (Vector2Int sourceCell in sourceCells)
    {
        if (!targetCells.Contains(sourceCell))
        {
            freeSourceCells.Add(sourceCell);
        }
    }

    if (displaced.Count != freeSourceCells.Count)
    {
        return false;
    }

    displaced.Sort((a, b) =>
    {
        int byRow = a.currentIndex.y.CompareTo(b.currentIndex.y);
        return byRow != 0 ? byRow : a.currentIndex.x.CompareTo(b.currentIndex.x);
    });
    freeSourceCells.Sort((a, b) =>
    {
        int byRow = a.y.CompareTo(b.y);
        return byRow != 0 ? byRow : a.x.CompareTo(b.x);
    });

    for (int i = 0; i < activeDragGroup.Count; i++)
    {
        occupancy.Remove(activeDragGroup[i].currentIndex);
    }

    for (int i = 0; i < activeDragGroup.Count; i++)
    {
        PuzzlePiece movingPiece = activeDragGroup[i];
        Vector2Int targetCell = targetByPiece[movingPiece];
        movingPiece.currentIndex = targetCell;
        occupancy[targetCell] = movingPiece;
        MovePieceToCell(movingPiece, targetCell, true, false);
    }

    for (int i = 0; i < displaced.Count; i++)
    {
        PuzzlePiece displacedPiece = displaced[i];
        Vector2Int freeCell = freeSourceCells[i];
        displacedPiece.currentIndex = freeCell;
        occupancy[freeCell] = displacedPiece;
        MovePieceToCell(displacedPiece, freeCell, true, false);
    }

    return true;
}
