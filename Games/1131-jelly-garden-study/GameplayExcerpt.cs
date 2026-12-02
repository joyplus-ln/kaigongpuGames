// Jelly Garden Workshop · 糖果消消乐 100 关 · LevelManager.GetMatches
// 用计数表跟踪已计入的物件，跳过已处理棋格，再按传入的数量阈值收集组合。
public List<List<Item>> GetMatches(FindSeparating separating = FindSeparating.NONE, int matches = 3)
{
    newCombines = new List<List<Item>>();
    //       List<Item> countedSquares = new List<Item>();
    countedSquares = new Hashtable();
    countedSquares.Clear();
    for (int col = 0; col < maxCols; col++)
    {
        for (int row = 0; row < maxRows; row++)
        {
            if (GetSquare(col, row) != null)
            {
                if (!countedSquares.ContainsValue(GetSquare(col, row).item))
                {
                    List<Item> newCombine = GetSquare(col, row).FindMatchesAround(separating, matches, countedSquares);
                    if (newCombine.Count >= matches)
                        newCombines.Add(newCombine);
                }
            }
        }
    }
    //print("global " + countedSquares.Count);
    //  Debug.Break();
    return newCombines;
}
