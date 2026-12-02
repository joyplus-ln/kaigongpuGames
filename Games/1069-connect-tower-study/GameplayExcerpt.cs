// Spanwell Studio · 同类塔归类 · BlockMovementController.MoveBlocks
// 从首个移入块往上下两侧数同类，只有连上原有同类块使连段变长时才发出匹配事件。
private void MoveBlocks(List<BlockController> blocks, PillarController fromPillar, PillarController toPillar)
{
    if (blocks.Count == 0) return;

    toPillar.AddBlocksToTop(blocks);
    DoMoveBlocksAnim(blocks, fromPillar, toPillar);

    var pillarBlocks = toPillar.GetAllBlocks().ToList();
    var toCompare = blocks[0];
    int startIndex = pillarBlocks.IndexOf(toCompare);
    int preMatchCount = 1;
    for (int i = startIndex + 1; i < pillarBlocks.Count; i++)
    {
        if (pillarBlocks[i].IsSameTag(toCompare))
            preMatchCount++;
        else break;
    }
    int matchCount = preMatchCount;
    for (int i = startIndex - 1; i >= 0; i--)
    {
        if (pillarBlocks[i].IsSameTag(toCompare))
            matchCount++;
        else break;
    }

    if (preMatchCount < matchCount)
        EventBus<BlocksMatchedEvent>.Publish(new BlocksMatchedEvent{ Tag = toCompare.Tag, MatchCount = matchCount});
}
