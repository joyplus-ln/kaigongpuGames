// Prism Parcel · 珠块输送与盒子解堵 · BlocksMover.TryMoveBlock
// 只选择尚有需求的同色盒，成功分拣一批便扣除五个所需单位并停止查找。
public void TryMoveBlock(ColorBlock block)
{
    foreach (DeckPoint deckPoint in deckManager.deckPoints)
    {
        if (deckPoint.box != null && deckPoint.box.isInDeck && deckPoint.box.id == block.id && deckPoint.box.requiredBlocks > 0)
        {
            deckPoint.box.requiredBlocks -= 5;
            block.Move(deckPoint.box);
            deckPoint.box.MovePointsUp();
            deckManager.PlayBlockFillAudio();
            return;
        }
    }
}
