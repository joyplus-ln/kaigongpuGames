using System;

namespace KaigongpuGames.Examples
{
    public static class BlockLineClear
    {
        // true 表示格子已占用。先找齐所有满行满列，再统一清空，避免交点重复计分。
        public static int ClearCompletedLines(bool[,] board)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));

            int height = board.GetLength(0);
            int width = board.GetLength(1);
            var rowCounts = new int[height];
            var columnCounts = new int[width];

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (!board[row, column])
                        continue;

                    rowCounts[row]++;
                    columnCounts[column]++;
                }
            }

            int cleared = 0;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (rowCounts[row] == width || columnCounts[column] == height)
                    {
                        board[row, column] = false;
                        cleared++;
                    }
                }
            }

            return cleared;
        }
    }
}
