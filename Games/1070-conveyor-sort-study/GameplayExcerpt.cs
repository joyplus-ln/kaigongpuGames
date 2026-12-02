// Looplane Studio · 传送带排序 · ItemSump.AddItemSetToSameType
// 按类型计算插入点，超出容量时先发溢出事件，再移除容量以外的记录。
private void AddItemSetToSameType(List<Item> newItems)
{
    if (newItems == null || newItems.Count == 0)
        return;

    var newItemsType = newItems[0].Type;
    var insertIndex = GetInsertIndex(newItemsType);
    _items.InsertRange(insertIndex, newItems);

    var isOverflow = _items.Count > _capacity;
    if (isOverflow)
    {
        GameEvents.RaiseSumpOverflow();
        _items.RemoveRange(_capacity, _items.Count - _capacity);
    }

    for (var i = 0; i < _items.Count && i < _capacity; i++)
    {
        var item = _items[i];

        TweenRunner.DoJump(new DoJumpRequest
        {
            Runner = this,
            Target = item.transform,
            EndPosition = ItemPoints[i].WorldPos,
            JumpPower = 1f,
            Duration = 0.15f,
            EndEulerAngles = ItemPoints[i].WorldRotEuler,
            PostAction = GameEvents.RaiseSumpItemAction
        });
    }
}
