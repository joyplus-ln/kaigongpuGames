// Mosscoil Workshop · 蠕虫堆堆乐 · WormController.IsBlockedAhead
// 方向先从棋盘局部坐标转成世界坐标，命中头部子物体会被排除。
private bool IsBlockedAhead()
{
    if (!head) return false;
    if (!root) root = transform;

    Vector3 dirWorld = root.TransformDirection((Vector3)moveDirGrid).normalized;
    if (dirWorld.sqrMagnitude < 0.0001f)
        return false;

    Vector3 origin = head.position + dirWorld * headCheckRadius;

    if (Physics.SphereCast(origin, headCheckRadius, dirWorld, out RaycastHit hit, cellSize))
    {
        // Nếu đụng object KHÔNG PHẢI là chính worm
        if (!hit.collider.transform.IsChildOf(head.transform))
        {
            // Ưu tiên phát âm thanh và rung ngay lập tức
            GameController.Instance.musicManager.PlayClickFailSound();
            if (GameController.Instance.useProfile.OnVibration) MMVibrationManager.Haptic(HapticTypes.HeavyImpact);

            PlayIdleAnim();
            headRenderer.sharedMaterial = GamePlayController.Instance.playerContain.wrongMaterial;
            hasCollided = true;
            return true;
        }
    }

    return false;
}
