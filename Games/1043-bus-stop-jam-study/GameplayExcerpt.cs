// Bus Stop Jam · 排队上车 · DockBehavior.CheckBusMatch
// 每送一人就复查公交是否还可接客和是否仍有座位，成功接客后将余下位置向左收拢。
private void CheckBusMatch()
{
    var bus = EnvironmentBehavior.CollectingBus;
    if (bus == null) return;
    if (!bus.IsAvailableToEnter || !bus.HasAvailableSit) return;

    bool removed = false;

    for (int i = 0; i < slots.Count; i++)
    {
        var slot = slots[i];

        if (slot.IsOccupied && slot.SlotCase.Behavior.LevelElement.ElementType == bus.Type)
        {
            bus.Collect(slot.SlotCase.Behavior);

            slot.RemoveSlot();

            removed = true;

            if (!bus.IsAvailableToEnter || !bus.HasAvailableSit) break;
        }
    }

    if (removed)
    {
        lastPickedObject = null;
        ShiftAllLeft();
    }
}
