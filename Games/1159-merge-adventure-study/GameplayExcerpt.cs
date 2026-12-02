// Merge Adventure · 二合订单与庭院翻新 · MergeController.CanMerge
// 目标不能是锁格，两个物品须同类型同等级且低于该物品的最高等级。
private bool CanMerge(MergeFieldObject source, MergeFieldObject target)
{
    if (source == null || target == null) return false;
    if (target is LockedCell) return false;
    if (source.TypeId != target.TypeId) return false;
    if (source.Grade != target.Grade) return false;

    MergeItemData data = database.GetItem(source.TypeId);
    return data != null && source.Grade < data.MaxGrade;
}
