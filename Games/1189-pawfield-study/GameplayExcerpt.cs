// Pawfield · 猫咪数独 1500 关 · LevelGenerator.IsRelatedToAnimal
// 同行、同列、同色区都互斥，八邻域内的对角格也不能同时有猫。
private static bool IsRelatedToAnimal(Tile animal, Tile tile)
{
    if (tile.row == animal.row || tile.col == animal.col)
        return true;
    if (tile.colorType == animal.colorType)
        return true;
    return Mathf.Abs(tile.row - animal.row) <= 1 && Mathf.Abs(tile.col - animal.col) <= 1;
}
