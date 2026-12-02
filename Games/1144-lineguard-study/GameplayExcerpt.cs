// Lineguard · 火柴人射击僵尸 · BoardInteractionService.TryMerge
// 目标必须是另一个同类同级零件，且被拖拽的零件仍可升级。
public bool TryMerge(PartInteractionHandler dragged, PartType type, int level)
{
    var results = new List<RaycastResult>();
    if (!RaycastUtility.RaycastFromPosition(out results, _input.CurrentMousePosition, LayerMask.GetMask("Part")))
        return false;

    foreach (var result in results)
    {
        var target = result.gameObject.GetComponent<PartInteractionHandler>();
        if (target == null || target == dragged) continue;
        if (target.PartType != type) continue;
        if (target.Level != level) continue;
        if (!dragged.CanUpgrade) continue;

        MergeInto(dragged, target);

        return true;
    }

    return false;
}
