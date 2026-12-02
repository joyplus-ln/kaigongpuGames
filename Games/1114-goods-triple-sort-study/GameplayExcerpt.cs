// Shelfbeam Workshop · 货柜消除 · ShelfController.CheckFirstRow
// 三格全部为空时先推进后排，有空格时结束检查，填满后只有三个商品编号一致才消除。
public void CheckFirstRow()
{
    if (type == ShelfType.TRIPLE)
    {
        if (shelfSlotList[0].waresInRowSlot[0] == null && shelfSlotList[0].waresInRowSlot[1] == null && shelfSlotList[0].waresInRowSlot[2] == null)
            PushRow();

        if (shelfSlotList[0].waresInRowSlot[0] == null || shelfSlotList[0].waresInRowSlot[1] == null || shelfSlotList[0].waresInRowSlot[2] == null)
            return;

        if ((shelfSlotList[0].waresInRowSlot[0].waresID == shelfSlotList[0].waresInRowSlot[1].waresID) &&
            (shelfSlotList[0].waresInRowSlot[1].waresID == shelfSlotList[0].waresInRowSlot[2].waresID))
            ClearFirstRow();
    }
    else if (type == ShelfType.SINGLE)
    {
        if (shelfSlotList.Count > 0)
            PushSingleShelf();
    }

}
