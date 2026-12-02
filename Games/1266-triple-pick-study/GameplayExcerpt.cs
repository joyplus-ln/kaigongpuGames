// Triple Pick · 限时 3D 收集消除 · DockBehavior.CalculateIndexSlots
// 找到同类后从该组继续向后寻找首个空槽或异类槽，找不到时返回无可用位置。
private int CalculateIndexSlots(ItemBehavior tileBehavior)
{
    for (int i = 0; i < slots.Count; i++)
    {
        SlotBehavior slot = slots[i];
        if (!slot.IsOccupied)
            return i;

        if (tileBehavior.IsSameType(slot.SlotCase.Behavior))
        {
            for (int j = i + 1; j < slots.Count; j++)
            {
                SlotBehavior nextSlot = slots[j];

                if (!nextSlot.IsOccupied)
                    return j;

                if (!slot.IsOccupied || !tileBehavior.IsSameType(nextSlot.SlotCase.Behavior))
                {
                    return j;
                }
            }
        }
    }

    return -1;
}
