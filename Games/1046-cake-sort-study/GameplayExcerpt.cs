// 蛋糕排序 · Cake Sort 3D Color Puzzle · Table.CheckDoneCreateWayMove
// 路线只有一个盘子、末盘没空间或沿线遇到空盘时立即结束，前序盘还留有匹配切片时才继续。
bool CheckDoneCreateWayMove()
{
    if (mapWay.Count == 1)
        return true;
    if (mapWay[mapWay.Count - 1].currentSpace == 0) return true;

    countMapRemain = 0;
    for (int i = 0; i < mapWay.Count-1; i++) {
        if (mapWay[i].currentCake == null)
            return true;
        if (mapWay[i].currentPieceSame > 0)
            countMapRemain++;
    }
    if (countMapRemain > 0) return false;
    return true;
}
