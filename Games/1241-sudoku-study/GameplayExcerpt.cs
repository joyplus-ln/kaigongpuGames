// Sudoku · 数独 · PuzzleData.CheckBoard
// 空格或错误格会阻止完成，题面给出的数字则从标准答案格取值做统计。
public bool CheckBoard(out List<int> numberCounts)
{
	bool isSolved = true;

	// Get a count of how many times each number appears on the board
	numberCounts = new List<int>();

	for (int i = 0; i < boardSize; i++)
	{
		numberCounts.Add(0);
	}

	// Check each cell for the number that is placed
	for (int row = 0; row < boardSize; row++)
	{
		for (int col = 0; col < boardSize; col++)
		{
			CellData cellData = cellDatas[row][col];
			CellType cellType = GetCellType(row, col);

			if (cellType == CellType.Blank)
			{
				isSolved = false;

				continue;
			}

			if (cellType == CellType.Incorrect)
			{
				isSolved = false;
			}

			int placedNumber = cellData.placedNumber;

			if (cellType == CellType.Clue)
			{
				placedNumber = GetBoardNumber(solvedState[row][col]);
			}

			numberCounts[placedNumber - 1]++;
		}
	}

	return isSolved;
}
