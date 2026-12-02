// Army Builder Factory · 军队建造工厂 · LoadableItemsFactory.CanEmmit
// 先检查所有料堆再取物，避免某一堆缺料时前面的物料已被消耗。
protected override bool CanEmmit()
{
    var b = base.CanEmmit();
    if (!b) return false;
    for (var i = 0; i < stacks.Length; i++)
    {
        var cost = costs[i];
        var stack = stacks[i];
        for (var c = 0; c < cost; c++)
        {
            if (cost > stack.Count)
                return false;
        }
    }

    for (var i = 0; i < stacks.Length; i++)
    {
        var cost = costs[i];
        var stack = stacks[i];
        for (var c = 0; c < cost; c++)
        {
            var item = stack.GetOne();
            if (ReferenceEquals(loadAnimation, null))
            {
                Destroy(item.gameObject);
            }
            else
            {
                loadAnimation.Load(item);
            }
        }
    }

    return true;
}
