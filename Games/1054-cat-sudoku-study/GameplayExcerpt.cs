// 猫咪数独 · Cat Grid Workshop · HintSolver.CheckPlacedCatEliminations
// 合并同一行、列、颜色区和邻格里的空位，集合去重后返回第一条可用提示。
private static HintResult CheckPlacedCatEliminations(GridManager gridManager, ColorSetting colorSetting)
{
    foreach (GridCell cat in gridManager.GetAllCells())
    {
        if (cat.currentState != CellState.Cat) continue;

        var toEliminate = new HashSet<GridCell>();
        foreach (GridCell c in gridManager.GetRowCells(cat.row))
            if (c.currentState == CellState.Empty) toEliminate.Add(c);
        foreach (GridCell c in gridManager.GetColumnCells(cat.column))
            if (c.currentState == CellState.Empty) toEliminate.Add(c);
        foreach (GridCell c in gridManager.GetRegionCells(cat.regionId))
            if (c.currentState == CellState.Empty) toEliminate.Add(c);
        foreach (GridCell c in gridManager.GetNeighborCells(cat))
            if (c.currentState == CellState.Empty) toEliminate.Add(c);

        if (toEliminate.Count == 0) continue;

        string label = RegionLabel(cat.regionId, colorSetting);
        return new HintResult
        {
            HintText = $"The {label} {GameplayManager.Instance.animalName} eliminates cells in its row, column, region, and neighbors",
            CellsToHighlight = new List<GridCell> { cat },
            CellsToEliminate = new List<GridCell>(toEliminate)
        };
    }
    return null;
}
