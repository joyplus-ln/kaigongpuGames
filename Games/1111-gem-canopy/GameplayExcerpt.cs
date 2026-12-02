// Gem Canopy（宝石林冠） · Supporter.isNoMoreMove
// 只尝试没有格子特效的非空位置，找到候选就记录两格并清除无解标记。
public bool isNoMoreMove()
{
    StopSuggestionAnim();
    AvaiableMove = new Vector2[2];
    AvaiableObj = new JewelObj[2];

    for (int x = 0; x < 7; x++)
    {
        for (int y = 0; y < 9; y++)
        {
            if (JewelSpawner.spawn.JewelGribScript[x, y] != null && GribManager.cell.GribCellObj[x, y].cell.CellEffect == 0)
            {
                obj = JewelSpawner.spawn.JewelGribScript[x, y];
                JewelObj obj1 = MoveChecker(x, y, obj);
                if (obj1 != null)
                {
                    AvaiableMove[0] = obj.jewel.JewelPosition;
                    AvaiableObj[0] = JewelSpawner.spawn.JewelGribScript[(int)AvaiableMove[0].x, (int)AvaiableMove[0].y];
                    AvaiableMove[1] = obj1.jewel.JewelPosition;
                    AvaiableObj[1] = JewelSpawner.spawn.JewelGribScript[(int)AvaiableMove[1].x, (int)AvaiableMove[1].y];
                    isNomove = false;
                    return true;
                }

            }
        }
    }
    isNomove = true;
    return false;
}
