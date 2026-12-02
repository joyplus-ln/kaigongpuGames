// Block Canopy · 方块林冠 · MainController.GetClearRows
// 把每个方块部件的局部行号加上整块偏移，落在有效区间的部件才参与计数。
public List<int> GetClearRows()
{
    int[] counts = new int[21];
    List<int> rows = new List<int>();
    foreach (Brick br in bricks)
    {
        foreach (BrickPart brickPart in br.parts)
        {
            int row = (int)(brickPart.pos.y + br.brickPos.y);
            if (row < 0 || row > 20) continue;
            counts[row]++;
            if (counts[row] == NUM_COL)
                rows.Add(row);
        }
    }
    return rows;
}
