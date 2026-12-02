// Sweet Sugar Workshop · 甜蜜糖果 · ItemStriped.CheckStripes
// 合并横竖两条命中线并去掉交点重复记录，再分别处理格内糖果和棋盘障碍。
private void CheckStripes(Item item1, Item item2)
{
    var list = new[] { item1, item2 };
    var stripes = list.Where(i =>
        i.currentType == ItemsTypes.HORIZONTAL_STRIPED || i.currentType == ItemsTypes.VERTICAL_STRIPED);
    stripes = stripes.OrderBy(i => i == GetItem).ToList();
    if (stripes.Count() < 2) return;
    item1.destroying = true;
    item2.destroying = true;
    item2?.DestroyBehaviour();
    SoundBase.Instance.PlayLimitSound(SoundBase.Instance.strippedExplosion);
    LevelManager.THIS.StripedShow(gameObject, false);
    LevelManager.THIS.StripedShow(gameObject, true);
    var list1 = GetSquaresInRow(GetItem.square, ItemsTypes.HORIZONTAL_STRIPED);
    var list2 = GetSquaresInRow(GetItem.square, ItemsTypes.VERTICAL_STRIPED);
    var lDistinct = list1.Union(list2).Distinct();
    if(square.type == SquareTypes.JellyBlock)
        LevelManager.THIS.levelData.GetTargetObject().CheckSquares(lDistinct.ToArray());

    foreach (var square in lDistinct)
    {
        if (square.Item != null ) square.Item.DestroyItem(true,this,this);
        else /*if(square.IsObstacle())*/ square.DestroyBlock();
    }
    LevelManager.THIS.levelData.GetTargetObject().CheckItems(list);
    item1.square.DestroyBlock();
    item1?.DestroyBehaviour();
}
