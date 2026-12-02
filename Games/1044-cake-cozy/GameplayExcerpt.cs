// Cake Cozy 蛋糕小窝 · BoardController.CheckCanMerge
// 拖动中跳过提示扫描，候选物品按 ID 归组，满级物品不加入候选池。
protected virtual void CheckCanMerge()
{
    if (CurrentMoveItem != null) return;
    Dictionary<string, List<IItem>> dicIcs = new Dictionary<string, List<IItem>>();
    for (int i = 0; i < ItemControllers.Count; i++)
    {
        var iid = ItemControllers[i].GetIngameItemData();
        if (iid.ITEM_STATUS == ITEM_STATUS.COBWEBBED || iid.ITEM_STATUS == ITEM_STATUS.NONE && !ItemControllers[i].TaskRequired() && !ItemControllers[i].DailyGameTaskRequired())
        {
            if (ItemControllers[i].IsMaxLevel())
                continue;
            if (dicIcs.ContainsKey(iid.ID))
                dicIcs[iid.ID].Add(ItemControllers[i]);
            else
                dicIcs.Add(iid.ID, new List<IItem>() { ItemControllers[i] });
        }
        ItemControllers[i].CalculatePriority();
    }
    Dictionary<string, List<IItem>> dicResult = new Dictionary<string, List<IItem>>();
    Dictionary<string, int> dicPriority = new Dictionary<string, int>();
    bool canContinue = false;
    foreach (var kv in dicIcs)
    {
        var listIC = kv.Value;
        if (listIC.Count < 2)
            continue;
        listIC = listIC.OrderByDescending(x => x.GetPriority()).ToList();
        for (int i = 0; i < listIC.Count; i++)
        {
            var idata = listIC[i].GetIngameItemData();
            if (idata.ITEM_STATUS == ITEM_STATUS.NONE)
            {
                if (i == 0)
                {
                    dicResult.Add(idata.ID, new List<IItem>() { listIC[i], listIC[1] });
                    dicPriority.Add(idata.ID, listIC[i].GetPriority() + listIC[1].GetPriority());
                }
                else
                {
                    dicResult.Add(idata.ID, new List<IItem>() { listIC[i], listIC[0] });
                    dicPriority.Add(idata.ID, listIC[i].GetPriority() + listIC[0].GetPriority());
                }
                canContinue = true;
                break;
            }
        }
    }
    if (canContinue)
    {
        var result = dicPriority.OrderByDescending(d => d.Value).Select(d => new
        {
            d.Key,
            d.Value
        });
        string id = result.ElementAt(0).Key;
        icCanMerge1 = dicResult[id][0];
        icCanMerge2 = dicResult[id][1];
        var tfCanMerge1 = GetItemHolder(icCanMerge1.GetIngameItemData().Point).GetTransform().position;
        var tfCanMerge2 = GetItemHolder(icCanMerge2.GetIngameItemData().Point).GetTransform().position;
        if (icCanMerge1 != null)
            icCanMerge1.DOCanMergeAnimation(Vector3.Normalize(tfCanMerge2 - tfCanMerge1));
        if (icCanMerge2 != null)
            icCanMerge2.DOCanMergeAnimation(Vector3.Normalize(tfCanMerge1 - tfCanMerge2));
    }
}// Kiểm tra vật phẩm có thể hợp nhất 
