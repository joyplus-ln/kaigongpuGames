// Gem Grotto · 宝石洞窟 · Cells.CheckFullCells
// 先去重落块覆盖的横纵坐标，只扫描这些行列，遇到特殊状态格时记下火箭触发标记。
public int CheckFullCells(BPoint[] matrix, int idTypeBlock)
{
	int num = 0;
	bool flag = true;
	bool flag2 = true;
	HashSet<int> hashSet = new HashSet<int>();
	HashSet<int> hashSet2 = new HashSet<int>();
	for (int i = 0; i < matrix.Length; i++)
	{
		hashSet.Add(matrix[i].x);
		hashSet2.Add(matrix[i].y);
	}
	foreach (int item in hashSet)
	{
		flag = true;
		for (int j = 0; j < Data.MATRIX_N; j++)
		{
			if (!IsActiveCell(item, j))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			num++;
			for (int k = 0; k < Data.MATRIX_N; k++)
			{
				cells[item, k].IsAbilityEat = true;
				if (cells[item, k].Status == 4)
				{
					Data.isHaveRocketFly = true;
				}
			}
		}
	}
	foreach (int item2 in hashSet2)
	{
		flag2 = true;
		for (int l = 0; l < Data.MATRIX_N; l++)
		{
			if (!IsActiveCell(l, item2))
			{
				flag2 = false;
				break;
			}
		}
		if (flag2)
		{
			num++;
			for (int m = 0; m < Data.MATRIX_N; m++)
			{
				cells[m, item2].IsAbilityEat = true;
				if (cells[m, item2].Status == 4)
				{
					Data.isHaveRocketFly = true;
				}
			}
		}
	}
	if (num > 0)
	{
		SoundManager.PlaySound("erase");
		if (Data.countHelp >= 4)
		{
			Manager.instance.SetScore(GetScore(num));
		}
		SetLabelScore(matrix, num, idTypeBlock);
	}
	return num;
}
