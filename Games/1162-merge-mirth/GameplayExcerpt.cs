// Merge Mirth 合合小镇 · MergeController.ExecuteMerge
// 原选中对象参与合成才会移交选中状态，源格和目标格周围都会尝试解锁。
private void ExecuteMerge(MergeFieldObject source, Vector2Int sourcePos,
                           MergeFieldObject target, Vector2Int targetPos)
{
    string typeId = source.TypeId;
    int newGrade  = source.Grade + 1;

    // Only the merge that actually involves the current selection should hand
    // selection over to the result — otherwise this would override whatever the
    // player selected elsewhere while the drag was still in progress.
    bool reselect = selectedObject == source || selectedObject == target;
    if (reselect)
        Deselect();

    Destroy(source.gameObject);
    Destroy(target.gameObject);
    mergeGrid.GetCell(targetPos).Occupant = null;
    draggedObject = null;

    MergeItemData itemData = database.GetItem(typeId);
    MergeFieldObject merged = mergeGrid.SpawnObject(itemData, newGrade, targetPos.x, targetPos.y);
    if (reselect)
        Select(merged);

    Checkpoint.Log($"Merged {typeId} → grade {newGrade}", gameObject);

    OnMerged?.Invoke(merged);

    ParticlesController.PlayParticle("Merge")?.SetPosition(merged.transform.position)
                                               .SetRotation(Quaternion.Euler(-180f, 0f, 0f));

    AudioController.PlaySound(AudioController.GetClip("item_merge"));

    UnlockNeighbors(targetPos);
    UnlockNeighbors(sourcePos);

    if (TryMarkItemSeen(typeId, newGrade))
        ShowNewItemFloatingText(merged.transform.position);

    ResetMergeHint();
    SyncSaveData();
}
