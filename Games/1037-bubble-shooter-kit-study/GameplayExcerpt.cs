using System;
using System.Collections.Generic;

namespace KaigongpuGames.Examples
{
    public static class HexBubbleSupport
    {
        private static readonly int[] RowOffset = { 0, 0, -1, -1, 1, 1 };
        private static readonly int[] ColumnOffset = { -1, 1, 0, 1, 0, 1 };

        // 第 0 行贴住天花板，奇数行向右错开半格。0 表示空位。
        public static int RemoveDetachedBubbles(int[,] board)
        {
            if (board == null)
                throw new ArgumentNullException(nameof(board));

            int height = board.GetLength(0);
            int width = board.GetLength(1);
            if (height == 0)
                return 0;

            var supported = new bool[height, width];
            var frontier = new Queue<(int Row, int Column)>();
            for (int column = 0; column < width; column++)
            {
                if (board[0, column] == 0)
                    continue;

                supported[0, column] = true;
                frontier.Enqueue((0, column));
            }

            // 从顶边沿六邻域扩散支撑，颜色不影响气泡之间能否相连。
            while (frontier.Count > 0)
            {
                var cell = frontier.Dequeue();
                for (int direction = 0; direction < RowOffset.Length; direction++)
                {
                    int vertical = RowOffset[direction];
                    int row = cell.Row + vertical;
                    int column = cell.Column + ColumnOffset[direction];
                    if (vertical != 0 && cell.Row % 2 == 0)
                        column--;

                    if (row < 0 || row >= height || column < 0 || column >= width)
                        continue;
                    if (board[row, column] == 0 || supported[row, column])
                        continue;

                    supported[row, column] = true;
                    frontier.Enqueue((row, column));
                }
            }

            int removed = 0;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (board[row, column] == 0 || supported[row, column])
                        continue;

                    board[row, column] = 0;
                    removed++;
                }
            }

            return removed;
        }
    }
}
