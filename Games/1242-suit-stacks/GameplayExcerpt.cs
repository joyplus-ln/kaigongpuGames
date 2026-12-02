// Suit Stacks · 花色叠叠 · Core.OnTubeClick
// 目标列必须有空位，且为空列或顶牌类型与选中牌一致。
private void OnTubeClick(TubeView tube)
{
    if (IsPointerOverUIObject())
    {
        return;
    }

    _vibrationController.VibratePop();

    var items = _tubeItems[tube];
    if (items.IsEmpty() && !IsItemsHighlighted)
    {
        Debug.Log("Has no items in tube");
        return;
    }

    if (_lastClickedTube == tube && IsItemsHighlighted)
    {
        UnhighlightItems(_highlitedItems);
        _lastClickedTube = null;
        return;
    }

    _lastClickedTube = tube;

    var tubeTopElement = items.LastOrDefault();
    var tubeItemType = tubeTopElement == null ? ItemType.None : tubeTopElement.Type;

    if (IsItemsHighlighted)
    {
        var emptyPlaces = tube.GetEmptyPlaces();
        var hasEmptyPlaces = emptyPlaces.Count > 0;
        var highlightedItemType = _highlitedItems.First().Type;
        var canPush = hasEmptyPlaces && (highlightedItemType == tubeItemType || tubeItemType == ItemType.None);

        if (canPush)
        {
            PushItems(_highlitedItems, _lastClickedTube);
        }
        else
        {
            UnhighlightItems(_highlitedItems);

            var popItems = PopItems(tubeItemType, tube);
            HighLightItems(popItems);
        }
    }
    else
    {
        var popItems = PopItems(tubeItemType, tube);
        HighLightItems(popItems);
    }
}
