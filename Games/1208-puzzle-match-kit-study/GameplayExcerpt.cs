using System;
using System.Collections.Generic;

namespace KaigongpuGames.Examples
{
    public static class AdjacentSwapMatch
    {
        // 用 0 表示空位。只清除由本次横向或纵向交换产生的匹配，失败时撤销交换。
        public static int SwapAndClear(int[,] board, int firstRow, int firstColumn, int secondRow, int secondColumn)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));
            if (!IsInside(board, firstRow, firstColumn) || !IsInside(board, secondRow, secondColumn))
                return 0;
            if (Math.Abs(firstRow - secondRow) + Math.Abs(firstColumn - secondColumn) != 1)
                return 0;

            int firstColor = board[firstRow, firstColumn];
            int secondColor = board[secondRow, secondColumn];
            if (firstColor == 0 || secondColor == 0 || firstColor == secondColor)
                return 0;

            board[firstRow, firstColumn] = secondColor;
            board[secondRow, secondColumn] = firstColor;

            // 一次交换至多从两个位置发起检测，交叉或重叠的消除结果只记一格。
            var matches = new HashSet<(int Row, int Column)>();
            MarkRun(board, firstRow, firstColumn, 1, 0, matches);
            MarkRun(board, firstRow, firstColumn, 0, 1, matches);
            MarkRun(board, secondRow, secondColumn, 1, 0, matches);
            MarkRun(board, secondRow, secondColumn, 0, 1, matches);

            if (matches.Count == 0)
            {
                board[firstRow, firstColumn] = firstColor;
                board[secondRow, secondColumn] = secondColor;
                return 0;
            }

            foreach (var cell in matches)
                board[cell.Row, cell.Column] = 0;

            return matches.Count;
        }

        private static void MarkRun(
            int[,] board, int row, int column, int rowStep, int columnStep,
            HashSet<(int Row, int Column)> matches)
        {
            int color = board[row, column];
            int first = 0;
            int last = 0;

            while (HasColor(board, row + (first - 1) * rowStep, column + (first - 1) * columnStep, color))
                first--;
            while (HasColor(board, row + (last + 1) * rowStep, column + (last + 1) * columnStep, color))
                last++;

            if (last - first + 1 < 3)
                return;

            for (int offset = first; offset <= last; offset++)
                matches.Add((row + offset * rowStep, column + offset * columnStep));
        }

        private static bool HasColor(int[,] board, int row, int column, int color)
        {
            return IsInside(board, row, column) && board[row, column] == color;
        }

        private static bool IsInside(int[,] board, int row, int column)
        {
            return row >= 0 && row < board.GetLength(0) && column >= 0 && column < board.GetLength(1);
        }
    }
}
