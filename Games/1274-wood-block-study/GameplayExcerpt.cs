// Wood Block Puzzle · 木头方块拼图 · Piece.CanPlacePieceOnBoard
// 每个子块只收集与它相距不超过 0.6 单位的可用格，最后比较匹配数量与子块数量。
public bool CanPlacePieceOnBoard()
{
    isUpdate = false;
    blocksOnBoard.Clear();
    for (int i = 0; i < blockObjs.Count; i++)
    {
        for (int j = 0; j < PlayingManager.Instance.GetCurrentBoard.GetBlocks.Count; j++)
        {
            BlockBoard blockBoard = PlayingManager.Instance.GetCurrentBoard.GetBlocks[j];
            if (!blockBoard.CanPlace) continue;
            float dst = Vector3.Distance(blockObjs[i].transform.position, blockBoard.transform.position);
            if (dst > .6f) continue;
            if (dst <= .6f)
            {
                blocksOnBoard.Add(blockBoard);
            }
        }
    }


    if (blocksOnBoard.Count == blockObjs.Count)
    {
        return true;
    }

    return false;
}
