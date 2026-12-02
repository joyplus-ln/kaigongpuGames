// Color Cube Shooter · 像素方块射击 · BoardManager.FireFeverWaveAllFollowersSimultaneous
// 只给有弹药且在等待的射手规划目标，先预留像素块，避免多个射手挑中同一块。
void FireFeverWaveAllFollowersSimultaneous()
{
    ResolveWaitingSlotsManager();
    if (waitingSlotsManager == null)
        return;

    var reservedCubes = new HashSet<PixelCube>();
    var plans = new List<(Follower follower, PixelCube target)>(8);

    IReadOnlyList<WaitingSlot> slots = waitingSlotsManager.SpawnedSlots;
    for (int i = 0; i < slots.Count; i++)
    {
        WaitingSlot slot = slots[i];
        if (slot == null)
            continue;
        Follower follower = slot.CurrentFollower;
        if (follower == null || follower.State != Follower.FollowerState.IN_WAITING)
            continue;
        if (follower.AmmoCount <= 0 || follower.ColorIndex < 0)
            continue;

        PixelCube target = FindClosestFeverTargetCubeExcluding(
            follower.ColorIndex,
            follower.transform.position,
            reservedCubes);
        if (target == null)
            continue;

        reservedCubes.Add(target);
        plans.Add((follower, target));
    }

    for (int p = 0; p < plans.Count; p++)
    {
        Follower follower = plans[p].follower;
        PixelCube target = plans[p].target;
        if (follower == null || target == null)
            continue;
        follower.TryFeverShootHomingAt(target);
    }
}
