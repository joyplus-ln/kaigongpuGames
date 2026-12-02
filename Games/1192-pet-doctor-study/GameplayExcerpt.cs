// Pet Doctor · 宠物医院 · AnimalBehaviour.CanBeCured
// 已经治愈或没有当前病症的动物无需护理，其余情况必须携带病症指定的道具。
public bool CanBeCured(IItemCarrying itemCarrying)
{
    if (isCured)
        return false;

    if (activeSickness == null)
        return false;

    return (itemCarrying != null && itemCarrying.HasItem(activeSickness.RequiredItem));
}
