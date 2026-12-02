// Lanternpin Workshop · 营救女孩打龙 · CannonSlot.FindTargetWithMatchingColor
// 只比较尚未被标记为目标的龙身节段，命中同色后立即返回。
private BodySegment FindTargetWithMatchingColor()
{
    var targetsInRange = LevelObject.Instance.GetTargetsInRange();

    foreach (var target in targetsInRange)
    {
        if (target != null && target.Type == BodySegment.SegmentType.BODY && !target.isTarget)
        {
            // Get colorIndex from target (you may need to implement this in BodySegment)
            int targetColorIndex = GetTargetColorIndex(target);

            if (targetColorIndex == cannonColorIndex)
            {
                return target;
            }
        }
    }

    return null;
}
