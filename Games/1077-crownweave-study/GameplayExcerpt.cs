// Crownweave · 帝国骑士战斗三消 · PuzzleController.CheckMatch
// 各方向独立检查两格距离并先校验棋盘边界，发现一组三连便立即返回。
private bool CheckMatch(Block block)
{
	BlockType type = block.Type;
	int x = block.X;
	int y = block.Y;
	if (x > 1 && type == arrBlock[x - 1, y].Type && type == arrBlock[x - 2, y].Type)
	{
		return true;
	}
	if (x < width - 2 && type == arrBlock[x + 1, y].Type && type == arrBlock[x + 2, y].Type)
	{
		return true;
	}
	if (y < height - 2 && type == arrBlock[x, y + 1].Type && type == arrBlock[x, y + 2].Type)
	{
		return true;
	}
	if (y > 1 && type == arrBlock[x, y - 1].Type && type == arrBlock[x, y - 2].Type)
	{
		return true;
	}
	return false;
}
