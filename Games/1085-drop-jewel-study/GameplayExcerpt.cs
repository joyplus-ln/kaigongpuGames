// Gemfall Workshop · 萨满消除 · BlockObj.PointCanMoveInLine
// 向右从宝石右缘之外开始检测，向左从左缘外一格开始检测，遇到占用便停止。
public int PointCanMoveInLine(bool max)
{
    int startX = GetIntPositionX;
    int y = GetIntPositionY;
    int width = PlayingController.gridWidth;
    int limit = 0;
    if (max)
    {
        startX += blockType;
        int count = 0;
        for (int i = startX; i < width; i++)
        {
            if (PlayingController.instance.gridInGame[y].gridList[i] != null)
            {
                return GetIntPositionX + count;
            }
            count++;
        }
        limit = GetIntPositionX + count;
    }
    else
    {
        for (int i = startX - 1; i >= 0; i--)
        {
            if (PlayingController.instance.gridInGame[y].gridList[i] != null)
            {
                return i + 1;
            }
        }
        limit = 0;
    }

    return limit;
}
