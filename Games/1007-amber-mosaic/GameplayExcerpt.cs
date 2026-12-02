// Amber Mosaic · 琥珀拼格 · GamePlay.CheckBoardStatus
// 只检查刚放下的方块触及的行列，无整行或整列时每格计 10 分。
void CheckBoardStatus()
{
	int placingShapeBlockCount = highlightingBlocks.Count;
	List<int> updatedRows = new List<int> ();
	List<int> updatedColumns = new List<int> ();

	List<List<Block>> breakingRows = new List<List<Block>> ();
	List<List<Block>> breakingColumns = new List<List<Block>> ();

	foreach (Block b in highlightingBlocks) {
		if (!updatedRows.Contains (b.rowID)) {
			updatedRows.Add(b.rowID);
		}
		if (!updatedColumns.Contains (b.columnID)) {
			updatedColumns.Add(b.columnID);
		}
	}
	highlightingBlocks.Clear ();

	foreach(int rowID in updatedRows) {
		List<Block> currentRow = GetEntireRow (rowID);
		if (currentRow != null) {
			breakingRows.Add (currentRow);
		}
	}

	foreach (int columnID in updatedColumns) {
		List<Block> currentColumn = GetEntireColumn (columnID);
		if (currentColumn != null) {
			breakingColumns.Add (currentColumn);
		}
	}

	if (breakingRows.Count > 0 || breakingColumns.Count > 0) {
		StartCoroutine(BreakAllCompletedLines(breakingRows, breakingColumns,placingShapeBlockCount));
	} else {
		BlockShapeSpawner.Instance.FillShapeContainer ();
		ScoreManager.Instance.AddScore (10 * placingShapeBlockCount);
	}

	if (GameController.gameMode == GameMode.BLAST || GameController.gameMode == GameMode.CHALLENGE) {
		Invoke ("UpdateBlockCount", 0.5F);
	}
}
