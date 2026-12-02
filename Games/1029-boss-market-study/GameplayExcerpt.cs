// Boss Market · 超市大亨 · ItemStandItemHandleOfficer.SellItem
// 有货时从列表末端取件，剩余库存变更后，通知所属区域的补货调度。
public Transform SellItem(CustomerBuyOfficer customerBuyOfficer)
{
    if (storageList.Count > 0)
    {
        Transform itemToSell = storageList[storageList.Count - 1];
        storageList.Remove(itemToSell);
        UpdateItemCounterText(storageList.Count);
        emptySlotAmount = capacity - storageList.Count;
        itemStandActor.belongingRoom.roomStuffOrganizeOfficer.ItemStandNeedsRefill(this);
        return itemToSell;
    }
    else
    {
        return null;
    }

}
