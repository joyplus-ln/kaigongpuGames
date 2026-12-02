// Clover Grid · 猫咪数独 1500 关和关卡编辑器 · LevelValidator.ValidateUniqueRowsAndColumns
// 用两个集合分别记录见过的行号和列号，重复加入时报告该轴上的冲突。
static void ValidateUniqueRowsAndColumns(List<(int row, int col)> queens, List<string> errors)
{
    var usedRows = new HashSet<int>();
    var usedCols = new HashSet<int>();

    foreach (var (row, col) in queens)
    {
        if (!usedRows.Add(row))
            errors.Add($"Row {row} has more than one cat.");
        if (!usedCols.Add(col))
            errors.Add($"Column {col} has more than one cat.");
    }
}
