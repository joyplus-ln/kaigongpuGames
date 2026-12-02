// 羊了个羊 TileMatch · Orchard Tile Workshop · DockBehavior.CheckDockMatch
// 已经进入移除流程的牌会打断计数，实际消除时也会跳过还在移动的牌。
private bool CheckDockMatch(bool remove = true)
{
    int counter = 1;
    var comparableRefference = slots[0].SlotCase.Behavior;
    var list = new List<ISlotable> { slots[0].SlotCase.Behavior };

    for (int i = 1; i < slots.Count; i++)
    {
        var slot = slots[i];

        if (!slot.IsOccupied) return false;

        var slotCase = slot.SlotCase;
        var element = slotCase.Behavior;

        if (counter == 0)
        {
            comparableRefference = element;
        }

        if (element.IsSameType(comparableRefference) && !slotCase.IsBeingRemoved && (!slot.SlotCase.IsMoving || !remove))
        {
            counter++;
            list.Add(element);

            if (counter == 3)
            {
                if (remove)
                {
                    RemoveMatch(list);

                    MatchCombined?.Invoke(list);
                }

                return true;
            }
        }
        else if (!slotCase.IsBeingRemoved)
        {
            counter = 1;
            comparableRefference = element;
            list = new List<ISlotable> { element };
        }
        else
        {
            counter = 0;
            list = new List<ISlotable>();
        }
    }

    return false;
}
