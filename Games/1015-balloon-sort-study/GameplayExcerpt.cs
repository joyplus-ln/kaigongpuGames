// Skybundle Studio · 彩球排序消除 · HolderManager.GetFrontHolderByColor
// 只比较活跃、未被预占且有空格的队首盒，匹配多个时取 Z 坐标最小的。
public HolderController GetFrontHolderByColor(PuzzleColor color)
{
    if (lanes == null) return null;

    HolderController best = null;
    float bestZ = float.MaxValue;

    foreach (var lane in lanes)
    {
        if (lane == null || lane.Count == 0) continue;

        HolderController front = lane[0]; // index 0 = first/bottom-most row
        if (front == null || !front.gameObject.activeSelf || front.IsDead) continue;
        if (front.MarkAsTarget) continue;
        if (front.IsMoving) continue;
        if (!front.HasAvailableSlot()) continue;

        if (front.Color == color && front.transform.position.z < bestZ)
        {
            best = front;
            bestZ = front.transform.position.z;
        }
    }

    return best;
}
