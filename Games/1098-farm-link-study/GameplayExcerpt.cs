// Farm Link Orchard · 农场水果连线 · BoardManager.AddBlockToPath
// 新格须与末格相邻且同类，重复摸到前一格会撤掉末格，特殊水果起手则禁止继续连线。
public void AddBlockToPath(Block block)
{
    //SpecialBlockEffect
    if (path.Count == 0)
    {
        path.Add(block);
        block.SetState(BlockState.Selected);
        return;
    }
    if (Block.IsSpecialBlock(path[0].type))
        return;
    if (path.Contains(block))
    {
        if (path.Count == 1)
            return;
        if (path[path.Count - 2] == block)
        {

            path[path.Count - 1].SetState(BlockState.Normal);
            path[path.Count - 2].lineRender.UnUsed();
            path[path.Count - 2].lineRender = LineRenderPooling.current.GetPooledObject().GetComponent<LineRender>();
            path[path.Count - 2].SetState(BlockState.Selected);
            path.RemoveAt(path.Count - 1);
        }
        return;
    }
    if (path[path.Count - 1].IsNear(block) && path[path.Count - 1].IsSameType(block))
    {
        path[path.Count - 1].DrawLine(block);
        path.Add(block);
        block.lineRender = LineRenderPooling.current.GetPooledObject().GetComponent<LineRender>();
        block.SetState(BlockState.Selected);
    }
}
