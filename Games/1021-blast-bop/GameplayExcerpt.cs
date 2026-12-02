// Blast Bop 方块蹦蹦爆 · LevelController.CanPlaceElement
// 先检查外接矩形是否超过棋盘的横纵坐标上界，再对实际占格的形状点检查重叠。
public static bool CanPlaceElement(LevelFigure figure, Vector2Int snapPosition)
{
    if (snapPosition.x != -1 && snapPosition.y != -1)
    {
        LevelElementBehavior[,] matrix = LevelRepresentation.LevelMatrix;
        for (int y = 0; y < figure.Size.y; y++)
        {
            for (int x = 0; x < figure.Size.x; x++)
            {
                int realX = snapPosition.x + x;
                int realY = snapPosition.y + y;

                if (realX >= matrix.GetLength(0) || realY >= matrix.GetLength(1))
                    return false;

                int index = y * figure.Size.x + x;
                if (!figure.Points[index].IsActive)
                    continue;

                if (matrix[realX, realY].IsOccupied)
                    return false;
            }
        }

        return true;
    }

    return false;
}
