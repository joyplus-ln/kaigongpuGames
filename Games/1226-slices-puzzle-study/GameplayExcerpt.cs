// Slices · 扇形拼盘 · Slot.CheckExplosion
// 用对六取模找左右邻盘，因此第一个和最后一个圆盘也相邻。
private bool CheckExplosion()
{
    if (IsFull())
    {
        var slots = MainController.instance.slots;
        int index = Array.IndexOf(slots, this);

        AddScoreEffect();
        slots[(index + 1) % 6].AddScoreEffect();
        slots[(index + 5) % 6].AddScoreEffect();

        Explode();
        slots[(index + 1) % 6].Explode();
        slots[(index + 5) % 6].Explode();

        return true;
    }
    return false;
}
