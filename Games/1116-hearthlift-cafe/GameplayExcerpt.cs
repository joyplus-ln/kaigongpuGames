// Hearthlift Cafe（暖炉餐厅） · GameProcess.GetMaxUpgradeLevel
// 从对应位置取首级价格、涨幅和上限，再用对数反推可买档数，最后按最大等级截断。
public int GetMaxUpgradeLevel(double cash, int reduce, int level, Location location, int floor = 0)
{
	float num = 0f;
	double num2 = 0.0;
	int num3 = 0;
	if (location != Location.Kitchen)
	{
		if (location != Location.Elevator)
		{
			if (location == Location.Restaurant)
			{
				num3 = this.configuration.restaurant.maxLevel;
				num = this.configuration.restaurant.upgradePriceFactor;
				num2 = this.GetUpgradePrice(level, 1, reduce, location, 0);
			}
		}
		else
		{
			num3 = this.configuration.elevator.maxLevel;
			num = this.configuration.elevator.upgradePriceFactor;
			num2 = this.GetUpgradePrice(level, 1, reduce, location, 0);
		}
	}
	else
	{
		num3 = this.configuration.kitchen.maxLevel;
		num = this.configuration.kitchen.upgradePriceFactor;
		num2 = this.GetUpgradePrice(level, 1, reduce, location, floor);
	}
	num = (num + 100f) / 100f;
	int num4 = (int)Math.Log(cash / num2 * (double)(num - 1f) + 1.0, (double)num);
	if (level + num4 > num3)
	{
		num4 = num3 - level;
	}
	return num4;
}
