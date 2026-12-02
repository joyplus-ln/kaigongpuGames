// Jade Atrium · 玉庭麻将 · MahjongTile.IsFreeToMatch
// 上层任一挡牌会直接锁定，若上方没有遮挡，左右同层至少需要一侧通畅。
public bool IsFreeToMatch()
{
    // use cached raw blockers
    GridObject bl = null;
    //check over blocked
    foreach (var gCell in rawOverBlockers)
    {
        bl = gCell.GetLayerObject(Layer + 1, false, true);
        if (bl) return false;
    }

    // check left blocked
    bl = null;
    foreach (var gCell in rawLeftBlockers)
    {
        bl = gCell.GetLayerObject(Layer, false, true);
        if (bl) break;
    }
    if (!bl) return true;

    // check right blocked
    GridObject blr = null;
    foreach (var gCell in rawRightBlockers)
    {
        blr = gCell.GetLayerObject(Layer, false, true);
        if (blr) break;
    }
    if (!blr) return true;

    return false;
}
