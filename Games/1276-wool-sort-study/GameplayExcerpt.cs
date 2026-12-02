// 玩个毛线 · Wool Sort Workshop · TargetMgr.CheckTemporarySlot
// 先扫可见槽且跳过移动中的毛线，没找到才从后向前扫隐藏暂存区。
private void CheckTemporarySlot()
{
    for (int i = 0; i < tmpNodeMgr.activeSlotCount; i++)
    {
        TmpRope tmp = tmpNodeMgr.tmpContents[i];
        if (tmp != null)
        {
            Target targetComp = FindMatchingTarget(tmp);
            if (!tmp.isAnimated && targetComp != null)
            {
                tmpNodeMgr.tmpContents[i] = null;
                FillOrder(tmp, targetComp, 5);
                return;
            }
        }
    }

    for (int k = tmpNodeMgr.hideTmpNode.childCount - 1; k >= 0; k--)
    {
        Transform tmp = tmpNodeMgr.hideTmpNode.GetChild(k);
        TmpRope screwComp = tmp.GetComponent<TmpRope>();
        Target targetComp = FindMatchingTarget(screwComp);
        if (targetComp != null)
        {
            FillOrder(screwComp, targetComp, 5);
            return;
        }
    }
}
