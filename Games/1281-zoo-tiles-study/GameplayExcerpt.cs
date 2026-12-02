// ZooTilesMatch3 · Meadow Tile Workshop · GameLevelManager.FindMatch3_ItemTile_Slots
// 凑满三个立即返回，没凑齐则返回已经找到的同类槽位。
public List<ItemTileSlot> FindMatch3_ItemTile_Slots(ItemTile _itemTile) {
    List<ItemTileSlot> listCheckMatch3_ItemTileSlot = new List<ItemTileSlot>();
    for (int i = 0; i < listItemSlots.Count; i++) {
        if (listItemSlots[i].itemTile.itemData.itemType == _itemTile.itemData.itemType) {
            listCheckMatch3_ItemTileSlot.Add(listItemSlots[i]);

            if (listCheckMatch3_ItemTileSlot.Count == 3) {
                return listCheckMatch3_ItemTileSlot;
            }
        }
    }

    return listCheckMatch3_ItemTileSlot;
}
