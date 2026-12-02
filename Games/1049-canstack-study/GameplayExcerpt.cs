// Canstack Studio · 打罐子大炮射击 · CannonShooter.IsBoxMoving
// 有父节点的箱子比较相邻采样的局部位置和旋转，根节点箱子则用刚体休眠和速度阈值。
private bool IsBoxMoving(Box box)
{
    Transform parent = box.transform.parent;
    if (parent == null)
    {
        return box.TryGetComponent<Rigidbody>(out var rigidbody) && !rigidbody.IsSleeping()
            && (rigidbody.linearVelocity.sqrMagnitude > positionDeltaThreshold
                || rigidbody.angularVelocity.sqrMagnitude > positionDeltaThreshold);
    }

    Vector3 localPos = box.transform.localPosition;
    Quaternion localRot = box.transform.localRotation;

    bool moved = false;

    if (lastLocalPositions.TryGetValue(box, out Vector3 prevPos))
        moved |= (localPos - prevPos).sqrMagnitude > positionDeltaThreshold;
    else
        moved = true; // first poll for this box, no baseline yet

    if (lastLocalRotations.TryGetValue(box, out Quaternion prevRot))
        moved |= Quaternion.Angle(localRot, prevRot) > rotationDeltaThreshold;

    lastLocalPositions[box] = localPos;
    lastLocalRotations[box] = localRot;

    return moved;
}
