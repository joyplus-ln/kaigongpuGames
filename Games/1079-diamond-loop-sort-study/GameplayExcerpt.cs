// Prismloop Workshop · 钻石循环 · CubeController.FindMatchingPot
// 先用横向距离筛选最靠近的合格容器，再尝试预占容量，预占失败时返回空。
private PotController FindMatchingPot()
{
    PotController best = null;
    float minDist = 100f;

    foreach (PotController pot in IngameManager.Instance.GridManager.AllPots)
    {
        if (pot == null) continue;
        if (!pot.IsOnConveyor || pot.IsFilled || !pot.CanCollect) continue;
        if (pot.RemainingCapacity <= 0) continue;
        if (!LevelData.Color32Equals(Color, pot.TargetColor)) continue;

        // X-axis proximity check — cube only claims pots directly above/below it
        float xDist = Mathf.Abs(transform.position.x - pot.transform.position.x);
        if (xDist > 1f) continue;

        if (xDist < minDist)
        {
            minDist = xDist;
            best = pot;
        }
    }

    // Reserve atomically — if TryReserve fails another cube beat us this frame
    if (best != null && !best.TryReserve())
        best = null;

    return best;
}
