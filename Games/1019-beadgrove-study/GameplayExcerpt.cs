// Beadgrove Studio · 拼豆 · SlotManager.ResortSlotItemsColorWiseFromStart
// 按每种颜色首次出现的顺序回填槽位，同色拼豆挨着放，再重新选中此前选中的色组。
public void ResortSlotItemsColorWiseFromStart()
{
    if (slotCells == null || slotCells.Count == 0) return;
    Dictionary<int, List<GridItem>> groups = new();
    List<int> order = new();
    int itemColor = -1;
    for (int i = 0; i < slotCells.Count; i++)
    {
        if (slotCells[i].isEmpty) continue;

        var item = slotCells[i].GetItem();
        int color = item.colorId;

        if (!groups.ContainsKey(color))
        {
            groups[color] = new List<GridItem>();
            order.Add(color);
        }

        groups[color].Add(item);
        if (slotCells[i].isSelected && itemColor == -1)
        {
            itemColor = color;
        }
    }
    for (int i = 0; i < slotCells.Count; i++)
    {
        slotCells[i].SetItem(null, false);
        slotCells[i].SetSelected(false, false);
    }
    int index = 0;
    for (int i = 0; i < order.Count; i++)
    {
        var color = order[i];
        var group = groups[color];

        for (int j = 0; j < group.Count; j++)
        {
            var item = group[j];

            slotCells[index].SetItem(item, true);
            index++;
        }
    }
    if (itemColor != -1)
    {
        LevelManager.Instance.gameplayManager.DeselectGridCells(slotCells, false);
        var selectedCells = slotCells.FindAll(c => !c.isEmpty && c.GetItem().colorId == itemColor);
        LevelManager.Instance.gameplayManager.SelectGridCells(selectedCells);
    }
}
