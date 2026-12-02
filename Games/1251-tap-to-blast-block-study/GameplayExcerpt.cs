// Panelgrove Workshop · 蚂蚁消消乐 · Item_SimpleBlock.OnUpdate
// 组内存在锁定方块时跳过预览，否则依次匹配彩球、炸弹和火箭的数量区间。
public override void OnUpdate()
{
    base.OnUpdate();

    if (Time.frameCount == updatedFrame)
        return;

    if (!RefreshIcon)
        return;

    if (isLocked())
        return;

    Dictionary<Item, bool> items = GetSameColorAround();
    if (items.Keys.ToList().Exists(i => i.isLocked()))
        return;

    if (items.Count >= grid.gameConfig.discoBallCreationChainMinCount &&
        items.Count <= grid.gameConfig.discoBallCreationChainMaxCount)
    {
        foreach (KeyValuePair<Item, bool> entry in items)
        {
            Item_SimpleBlock block = entry.Key as Item_SimpleBlock;
            if (block != null)
            {
                block.ChangeToDiscoBallIcon();
                block.OnUpdated();
            }
        }
    }
    else if (items.Count >= grid.gameConfig.bombCreationChainMinCount &&
        items.Count <= grid.gameConfig.bombCreationChainMaxCount)
    {
        foreach (KeyValuePair<Item, bool> entry in items)
        {
            Item_SimpleBlock block = entry.Key as Item_SimpleBlock;
            if (block != null)
            {
                block.ChangeToBombIcon();
                block.OnUpdated();
            }
        }
    }
    else if (items.Count >= grid.gameConfig.rocketCreationChainMinCount &&
       items.Count <= grid.gameConfig.rocketCreationChainMaxCount)
    {
        foreach (KeyValuePair<Item, bool> entry in items)
        {
            Item_SimpleBlock block = entry.Key as Item_SimpleBlock;
            if (block != null)
            {
                block.ChangeToMissleIcon();
                block.OnUpdated();
            }
        }
    }
    else
    {
        foreach (KeyValuePair<Item, bool> entry in items)
        {
            Item_SimpleBlock block = entry.Key as Item_SimpleBlock;
            if (block != null)
            {
                block.ChangeToNormalIcon();
                block.OnUpdated();
            }
        }
    }
}
