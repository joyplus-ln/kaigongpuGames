// Sort The Bubbles · 彩球排序 · TheStack.IsFullSameColor
// 空筐视为已整理，其余筐必须正好装有四颗同色球。
public bool IsFullSameColor()
{
    if (bubbles.Count == 0) return true;
    if (bubbles.Count != 4) return false;

    int type = bubbles[0].type;
    for(int i = 1; i < 4; i++)
    {
        if (bubbles[i].type != type) return false;
    }
    return true;
}
