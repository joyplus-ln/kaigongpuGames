// Fruit Mania · 水果消消乐 · Square.FindMoreMatches
// 标记为仅处理下落时只纳入新生成水果，普通模式则可搜索四邻的同色可组合对象。
Hashtable FindMoreMatches(int spr_COLOR, Hashtable countedSquares, FindSeparating separating, Hashtable countedSquaresGlobal = null)
{
    var globalCounter = true;
    if (countedSquaresGlobal == null)
    {
        globalCounter = false;
        countedSquaresGlobal = new Hashtable();
    }

    if (Item == null || Item.destroying || Item.falling)
        return countedSquares;
    //    if (LevelManager.This.countedSquares.ContainsValue(this.item) && globalCounter) return countedSquares;
    if (Item.color == spr_COLOR && !countedSquares.ContainsValue(Item) && Item.currentType != ItemsTypes.INGREDIENT && Item.currentType != ItemsTypes.MULTICOLOR && !Item
            .falling && Item.Combinable)
    {
        if (LevelManager.THIS.onlyFalling && Item.JustCreatedItem)
            countedSquares.Add(countedSquares.Count - 1, Item);
        else if (!LevelManager.THIS.onlyFalling)
            countedSquares.Add(countedSquares.Count - 1, Item);
        else
            return countedSquares;

        //			if (separating == FindSeparating.VERTICAL)
        {
            if (GetNeighborTop() != null)
                countedSquares = GetNeighborTop().FindMoreMatches(spr_COLOR, countedSquares, FindSeparating.VERTICAL);
            if (GetNeighborBottom() != null)
                countedSquares = GetNeighborBottom().FindMoreMatches(spr_COLOR, countedSquares, FindSeparating.VERTICAL);
        }
        //			else if (separating == FindSeparating.HORIZONTAL)
        {
            if (GetNeighborLeft() != null)
                countedSquares = GetNeighborLeft().FindMoreMatches(spr_COLOR, countedSquares, FindSeparating.HORIZONTAL);
            if (GetNeighborRight() != null)
                countedSquares = GetNeighborRight().FindMoreMatches(spr_COLOR, countedSquares, FindSeparating.HORIZONTAL);
        }
    }
    return countedSquares;
}
