// Tilegrove Studio · 彩色方块消除大冒险 · MovableItem.CheckRaySensor
// 没有检测物时允许通过，第一件检测物是支持当前颜色的出口时也放行，其他命中会挡住。
private bool CheckRaySensor(RaySensor raySensor)
{
    if (raySensor.GetDetections().Count > 0)
    {
        Cutter cutter = raySensor.GetNearestDetection().GetComponent<Cutter>();

        if (cutter && cutter.cutterColors.Contains(color))
        {
            cutter.SetCutterParticleColor(color);
            Debug.Log("Cutter");
            canDrag = false;
            return true;
        }
        else
        {
            canDrag = true;
            return false;
        }
    }
    else
    {
        Debug.Log("No detection");
        canDrag = false;
        return true;
    }
}
