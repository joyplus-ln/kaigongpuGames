// Screw Puzzle Game 3D · 3D 螺丝装盒 · ScrewItem.MoveToTarget
// 已在暂存区的异色螺丝继续留在原位，避免重复占用空孔。
public void MoveToTarget(bool isOnHole = false, bool isBreakLimitBox = false,
    HoleStorageItem hole = null)
{

    // Gm.HoleStorageController.ResetHoleHasScrews(indexHole);
    //maskObject.isHasScrew =  false;
    Debug.Log("AutoCatchScrew isBreakLimitBox " + isBreakLimitBox);
    if (_typeColor == Gm.BoxController.CurrentBox.TypeColor)
    {
        Gm.BoxController.SetParentScrewInBox(transform, this, isBreakLimitBox,
            MoveScrewTween, hole: hole);
    }
    else
    {
        Debug.Log("Move in hole");
        if (isOnHole) return;
        transform.SetParent(Gm.HoleStorageController.GetHoleStorageEmpty(this));
        MoveScrewTween(true);
    }
}
