// Shardgrid Studio · 色块消除 · BlastSlotManager.TryMoveToSlot
// 锁住的槽位直接跳过，找到空槽或已淘汰炮台的位置之后才从队首取炮台。
void TryMoveToSlot(int queueCol)
{
    // Find first empty unlocked slot
    int emptySlot = -1;
    for (int i = 0; i < SLOT_COUNT; i++)
    {
        if (slotLocked[i]) continue;
        if (activeSlots[i] == null || activeSlots[i].isDead)
        {
            emptySlot = i;
            break;
        }
    }

    if (emptySlot == -1) return; // All slots full

    BlastCannon cannon = queueColumns[queueCol][0];
    queueColumns[queueCol].RemoveAt(0);

    // Clean up dead slot occupant
    if (activeSlots[emptySlot] != null && activeSlots[emptySlot].isDead)
    {
        Destroy(activeSlots[emptySlot].gameObject);
    }

    activeSlots[emptySlot] = cannon;
    cannon.inSlot = true;
    SoundManager.Instance?.PlayCannonPlace();
    cannon.SetFaded(false);
    cannon.SetOutlineColored(); // Switch from thick black to thinner colored outline
    cannon.MoveTo(GetSlotPosition(emptySlot));

    // Refresh queue visuals - bring next to front
    UpdateQueueVisuals(queueCol);
}
