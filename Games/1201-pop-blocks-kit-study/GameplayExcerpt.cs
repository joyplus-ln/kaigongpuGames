using System;
using System.Collections.Generic;

namespace KaigongpuGames.Examples
{
    public static class ColorGroupPop
    {
        private static readonly int[] RowOffset = { -1, 1, 0, 0 };
        private static readonly int[] ColumnOffset = { 0, 0, -1, 1 };

        // 棋盘第 0 行在顶部，0 表示空位。只允许上下左右相邻的同色方块成组。
        public static int PopConnectedGroup(int[,] board, int startRow, int startColumn, int requiredCount)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));
            if (requiredCount < 1)
                throw new ArgumentOutOfRangeException(nameof(requiredCount));

            int height = board.GetLength(0);
            int width = board.GetLength(1);
            if (startRow < 0 || startRow >= height || startColumn < 0 || startColumn >= width)
                return 0;

            int color = board[startRow, startColumn];
            if (color == 0)
                return 0;

            var group = new List<(int Row, int Column)> { (startRow, startColumn) };
            var visited = new bool[height, width];
            visited[startRow, startColumn] = true;
            for (int index = 0; index < group.Count; index++)
            {
                var current = group[index];
                for (int direction = 0; direction < RowOffset.Length; direction++)
                {
                    int row = current.Row + RowOffset[direction];
                    int column = current.Column + ColumnOffset[direction];
                    if (row < 0 || row >= height || column < 0 || column >= width)
                        continue;
                    if (visited[row, column] || board[row, column] != color)
                        continue;

                    visited[row, column] = true;
                    group.Add((row, column));
                }
            }

            if (group.Count < requiredCount)
                return 0;

            foreach (var cell in group)
                board[cell.Row, cell.Column] = 0;

            // 从底部往上写入非空方块，留下空位且保留每列原有的上下顺序。
            for (int column = 0; column < width; column++)
            {
                int writeRow = height - 1;
                for (int row = writeRow; row >= 0; row--)
                {
                    if (board[row, column] != 0)
                        board[writeRow--, column] = board[row, column];
                }

                while (writeRow >= 0)
                    board[writeRow--, column] = 0;
            }

            return group.Count;
        }
    }
}
