// 2248 数字掉落合成方块 · Number Drop · Board.GetCurrentMerges
// 先处理刚落下或上次合并的块，已分配到一对的块会从待匹配队列移除。
private IEnumerable<BlockMergeData> GetCurrentMerges()
{
    if (LastMergedBlock == null)
        LastMergedBlock = DroppingBlock;

    if (LastMergedBlock == null)
        throw new InvalidDataException();

    var pendingBlocksFroMerge = _grids.Where(g => g.Block != null).Select(g => g.Block)
        .Except(new[] {LastMergedBlock}).ToList();
    pendingBlocksFroMerge.Insert(0,LastMergedBlock);

    while (pendingBlocksFroMerge.Count > 0)
    {
        var holder = pendingBlocksFroMerge.First().Holder;
        foreach (var gridHolder in GetAdjacentHolderInOrder(holder.Coordinate))
        {
            if (gridHolder.Block != null && pendingBlocksFroMerge.Contains(gridHolder.Block) &&
                gridHolder.Block.Number == holder.Block.Number)
            {
                var firstHolder = gridHolder.Coordinate.y > holder.Coordinate.y ? gridHolder : holder;
                var secondHolder = gridHolder == firstHolder ? holder : gridHolder;

                yield return new BlockMergeData
                {
                    FirstBlock = firstHolder.Block,
                    SecondBlock = secondHolder.Block
                };

                pendingBlocksFroMerge.Remove(gridHolder.Block);
                break;
            }
        }

        pendingBlocksFroMerge.Remove(holder.Block);
    }
}
