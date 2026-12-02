// Falling Pixels · Model.CheckMap
// 没有满行就继续触发下落，有满行则切入消行状态并播放清除动画。
private void CheckMap()
{
    var fullRows = new List<int>();
    for (int row = 0; row < kMaxRows; row++)
    {
        if (CheckIsRowFull(row))
            fullRows.Add(row);
    }

    Row += fullRows.Count;
    UpdateScore(fullRows.Count);
    if (fullRows.Count > 0)
        UpdateLevel();
    SaveData();
    EventManager.Instance.Fire(UIEvent.REFRESH_SCORE, 0);

    if (fullRows.Count == 0)
    {
        GameManager.Instance.ShapeFallDown();
        return;
    }

    GameManager.Instance.BeginLineClear();
    AnimateRowClear(fullRows);
}
