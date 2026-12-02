// Block Shooter · 方块射击 · ShooterBlock.ShootGroupRoutine
// 跳过空行和已越过射程的行，在每次射击前复查目标是否仍存在且未被其他弹丸锁定。
private IEnumerator ShootGroupRoutine(BlockGroup group)
{
    float laneDelay = GameManager.Instance != null && GameManager.Instance.config != null 
        ? GameManager.Instance.config.fireRate 
        : 0.15f;
    const float rowTimeout = 15f;

    BlockGroup currentGroup = group;

    while (currentGroup != null && !IsDepleted)
    {
        int startRow = FindStartRow(currentGroup);

        for (int row = startRow; row < currentGroup.RowCount && !IsDepleted; row++)
        {
            // If there are no live blocks left in this row, skip it immediately to prevent freezing
            if (!RowHasLiveBlocks(currentGroup, row)) continue;

            // If the row has already passed/exited the fire range, skip it
            if (RowIsPastFireRange(currentGroup, row)) continue;

            // Wait until at least one live block from this row is in FireRange.
            float waited = 0f;
            while (!RowHasBlockInRange(currentGroup, row) && RowHasLiveBlocks(currentGroup, row) && !RowIsPastFireRange(currentGroup, row) && waited < rowTimeout && !IsDepleted)
            {
                yield return null;
                waited += Time.deltaTime;
            }

            // Fire even if blocks slipped past FireRange at high speed — homing projectile will chase them
            if (!RowHasLiveBlocks(currentGroup, row)) continue;

            // Fire all lanes in the row — highest index first.
            bool firedAny = false;
            for (int lane = currentGroup.LaneCount - 1; lane >= 0 && !IsDepleted; lane--)
            {
                var block = currentGroup.GetBlock(row, lane);
                if (block == null || block.IsDestroyed || block.IsTargeted) continue;

                if (firedAny)
                {
                    yield return new WaitForSeconds(GetActiveFireRate());
                    // Re-check after yield — another shooter may have claimed this block during the delay
                    if (block == null || block.IsDestroyed || block.IsTargeted) continue;
                }

                firedAny = true;
                FireAt(block);
            }
        }

        // Wait 1 frame before finding the next group to prevent lockups and let physics settle
        yield return null;
        currentGroup = FindMatchingGroup();
    }

    _isShooting = false;
    _shootCoroutine = null;
}
