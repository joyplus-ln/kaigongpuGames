// Impostor Sort Puzzle · 彩色角色排序 · Box.isDoneBox
// 数量必须等于列容量，再用栈顶角色编号与箱中全部编号逐个比较。
public bool isDoneBox()
{

    if (imposterStack.Count == gpc.maxValueCols)
    {
        int firstID = imposterStack.Peek().id;
        foreach (var imposter in imposterStack)
        {
            if (imposter.id != firstID) return false;
        }

        return true;
    }

    return false;
}
