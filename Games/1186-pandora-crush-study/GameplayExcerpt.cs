// Pandora's Crush · FieldBoard.GetMatches
// 通过已计数表跳过搜索过的宝石，匹配数量默认至少为三枚。
public List<List<Item>> GetMatches(FindSeparating separating = FindSeparating.NONE, int matches = 3)
{
    var newCombines = new List<List<Item>>();
    countedSquares = new Hashtable();
    countedSquares.Clear();
    for (var col = 0; col < fieldData.maxCols; col++)
    {
        for (var row = 0; row < fieldData.maxRows; row++)
        {
            if (GetSquare(col, row) != null)
            {
                if (!countedSquares.ContainsValue(GetSquare(col, row).Item))
                {
                    var newCombine = GetSquare(col, row).FindMatchesAround(separating, matches, countedSquares);
                    if (newCombine.Count >= matches)
                        newCombines.Add(newCombine);
                }
            }
        }
    }
    return newCombines;
}
