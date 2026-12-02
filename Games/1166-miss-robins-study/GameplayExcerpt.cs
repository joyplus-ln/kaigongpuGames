// Miss Robins · 三消与家装 · Slot.ApplySlotGravity
// 悬停格跳过重力，沙流只在目标不受其他生成或进棋路径覆盖时生效。
public void ApplySlotGravity()
{
	if (isSlotGravitySuspended)
	{
		return;
	}
	if (canGenerateChip && !isSomethingMoveableByGravityInSlot)
	{
		GenerateChip();
	}
	else
	{
		if (!isSomethingMoveableByGravityInSlot)
		{
			return;
		}
		MoveContentsToSlotParams moveParams = default(MoveContentsToSlotParams);
		List<MoveToSlot> allMoveToSlots = this.allMoveToSlots;
		int num = 0;
		MoveToSlot moveToSlot;
		Slot slot;
		while (true)
		{
			if (num < allMoveToSlots.Count)
			{
				moveToSlot = allMoveToSlots[num];
				slot = moveToSlot.slot;
				if (slot.CanAcceptFallingChip(this) && (moveToSlot.type != MoveToSlotType.Sandflow || !slot.isReacheableByGeneratorOrChip))
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		moveParams.isFromPortal = (moveToSlot.type == MoveToSlotType.Portal);
		MoveContentsToSlotByGravity(slot, moveParams);
	}
}
