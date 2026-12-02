// Block Blast Puzzle · 拖放消行与宝石收集 · FiguresHandler.EvaluateFigurePlacement
// 越界或重叠返回 -1，合法时临时写入棋盘，评分后撤回这次占格。
public int EvaluateFigurePlacement(LevelFigure figure, bool[,] matrix, Vector2Int position)
{
    int weight = figure.DefaultWeight;

    // Check if the figure can be placed and calculate weight
    for (int y = 0; y < figure.Size.y; y++)
    {
        for (int x = 0; x < figure.Size.x; x++)
        {
            int realX = position.x + x;
            int realY = position.y + y;

            if (realX >= matrix.GetLength(0) || realY >= matrix.GetLength(1))
            {
                return -1; // Out of bounds
            }

            int index = y * figure.Size.x + x;
            if (figure.Points[index].IsActive && matrix[realX, realY])
            {
                return -1; // Overlapping
            }
        }
    }

    // Place the figure temporarily to evaluate its impact
    PlaceFigure(ref matrix, figure, position, true);

    // Add extra weight if figure simple can be placed
    weight += 3;

    weight += GetFigureWeight(ref matrix, figure, position);

    // Remove the figure from the matrix
    PlaceFigure(ref matrix, figure, position, false);

    return weight;
}
