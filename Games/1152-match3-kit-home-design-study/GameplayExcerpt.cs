// Hearthloom Studio · 三消家装 · MatchManagerUtils.TryGetValidSwapItems
// 移动中的棋子会被排除，两边格子都必须能进入、离开和拖动，且至少一枚棋子适合参与匹配搜索。
public static bool TryGetValidSwapItems(
    SquareCollection squareCollection,
    int swapFromIndex,
    int swapToIndex,
    out Item fromItem,
    out Item toItem)
{
    fromItem = null;
    toItem = null;

    if (swapFromIndex < 0 || swapToIndex < 0 ||
        swapFromIndex >= squareCollection.Length || swapToIndex >= squareCollection.Length)
    {
        return false;
    }

    fromItem = squareCollection[swapFromIndex]?.Item;
    toItem = squareCollection[swapToIndex]?.Item;
    if (fromItem == null || toItem == null)
    {
        return false;
    }

    if ((fromItem._itemFlags & (Item.ItemFlags.Falling | Item.ItemFlags.Animating | Item.ItemFlags.Destroying)) != 0)
    {
        return false;
    }

    if ((toItem._itemFlags & (Item.ItemFlags.Falling | Item.ItemFlags.Animating | Item.ItemFlags.Destroying)) != 0)
    {
        return false;
    }

    if (!fromItem.Square.CanGoOut() ||
        !toItem.Square.CanGoOut() ||
        !fromItem.Square.CanGoInto() ||
        !toItem.Square.CanGoInto() ||
        !fromItem.Square.CanDrag() ||
        !toItem.Square.CanDrag() ||
        !fromItem.ItemBehaviour.Switchable ||
        !toItem.ItemBehaviour.Switchable)
    {
        return false;
    }

    return IsMatchSearchCandidate(fromItem) || IsMatchSearchCandidate(toItem);
}
