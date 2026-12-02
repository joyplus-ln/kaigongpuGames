// 3D 色块消除 · Color Block Jam · BlockBase.IsAllRaycastToGate
// 按门朝向选出每行或每列最外侧的小格，任何一条边缘射线未命中目标门就拒绝出场。
public bool IsAllRaycastToGate(IGate gate)
{
    DirectionRotation dirGate = gate.DirectionGate();
    Vector2 dirV2 = dirGate.ToVector2();

    if (miniBlocks.Count > 0)
    {
        List<MiniBlock> miniBlockDetech = dirGate switch
        {
            DirectionRotation.Top => miniBlocks.GroupBy(item => item.posX)
                                                                .Select(group => group.OrderByDescending(item => item.posY).First())
                                                                .ToList(),
            DirectionRotation.Bottom => miniBlocks.GroupBy(item => item.posX)
                                                                .Select(group => group.OrderBy(item => item.posY).First())
                                                                .ToList(),
            DirectionRotation.Left => miniBlocks.GroupBy(item => item.posY)
                                                                .Select(group => group.OrderBy(item => item.posX).First())
                                                                .ToList(),
            DirectionRotation.Right => miniBlocks.GroupBy(item => item.posY)
                                                                .Select(group => group.OrderByDescending(item => item.posX).First())
                                                                .ToList(),
            _ => new(),
        };
        foreach (MiniBlock miniBlock in miniBlockDetech)
        {
            if (!miniBlock.CheckRayToGate(dirV2, gate))
                return false;
        }
        return true;
    }
    Debug.LogError("Null Mini Block!!");
    return false;


}
