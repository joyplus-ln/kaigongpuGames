// Pawpalette Workshop · 萌猫合并卡牌 · GameManager.CanAutoMerge
// 空槽跳过，每张有效卡只和后续槽比较，物品 ID 相同就认定存在一对。
private bool CanAutoMerge()
{
    for (int i = 0; i < _listBeatTraning.Count - 1; i++)
    {
        if (_listBeatTraning[i].GetData() != null)
        {
            for (int j = i + 1; j < _listBeatTraning.Count; j++)
            {
                if (_listBeatTraning[j].GetData() != null)
                {
                    if (_listBeatTraning[i].GetData().ID == _listBeatTraning[j].GetData().ID)
                        return true;
                }
            }
        }
    }

    return false;
}
