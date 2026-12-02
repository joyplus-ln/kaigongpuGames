// Lattice Doubling（六格倍增） · Game.CheckEnd
// 错列布局下，奇数列向其他列搜索时要额外调整邻格的纵坐标。
public void CheckEnd(bool isTip = false)
{
	for (int i = 0; i < this.cellSizeX; i++)
	{
		for (int j = 0; j < this.cellSizeY; j++)
		{
			for (int k = 0; k < this.CheckArrow.GetLength(0); k++)
			{
				int num = (int)this.dots[i][j].mPos.x + this.CheckArrow[k, 0];
				int num2;
				if ((int)this.dots[i][j].mPos.x % 2 == 0 || this.CheckArrow[k, 0] == 0)
				{
					num2 = (int)this.dots[i][j].mPos.y + this.CheckArrow[k, 1];
				}
				else
				{
					num2 = (int)this.dots[i][j].mPos.y + this.CheckArrow[k, 1] + 1;
				}
				if (num >= 0 && num < this.cellSizeX && num2 >= 0 && num2 < this.cellSizeY && this.dots[i][j].numberLevel == this.dots[num][num2].numberLevel)
				{
					return;
				}
			}
		}
	}
	int num3 = 0;
	int num4 = 1;
	int num5 = 0;
	for (int l = 0; l < this.cellSizeY; l++)
	{
		while (num5 < this.cellSizeX && num5 >= 0)
		{
			this.dots[num5][l].PlayTipScale((float)num3 * 0.02f, false, 1.5f);
			num3++;
			num5 += num4;
		}
		num4 = -num4;
		num5 = ((num4 <= 0) ? (this.cellSizeX - 1) : 0);
	}
	base.Invoke("GameFinish", (float)num3 * 0.02f + 0.36f);
}
