// Cat Tower Blast Study · 3D 旋转猫咪消除 · TowerControll.isValidMatch
// 只核对上下左右四个预计算的邻位，邻位上的静态块不能加入匹配。
public bool isValidMatch(GameObject matchGO)
{
	if (firstMatch != null)
	{
		int num = firstMatch.GetComponent<Block>().ren;
		int num2 = firstMatch.GetComponent<Block>().col;
		GameObject gameObject = blockGrid[upBlock(num), num2];
		if (matchGO == gameObject && !gameObject.GetComponent<Block>().staticBlock)
		{
			return true;
		}
		gameObject = blockGrid[downBlock(num), num2];
		if (matchGO == gameObject && !gameObject.GetComponent<Block>().staticBlock)
		{
			return true;
		}
		gameObject = blockGrid[num, rightBlock(num2)];
		if (matchGO == gameObject && !gameObject.GetComponent<Block>().staticBlock)
		{
			return true;
		}
		gameObject = blockGrid[num, leftBlock(num2)];
		if (matchGO == gameObject && !gameObject.GetComponent<Block>().staticBlock)
		{
			return true;
		}
	}
	return false;
}
