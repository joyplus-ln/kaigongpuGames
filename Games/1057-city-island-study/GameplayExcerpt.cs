// City Island 5 · 城市岛屿建造 · BuildingProperties.GetConstructionCost
// 常规货币额度用完后改用金币，金币价格随场上和仓库里的既有金币建筑数量增加。
public Currency GetConstructionCost(GameState gameState, GameStats gameStats, BuildingWarehouseManager buildingWarehouseManager)
{
	Currency currency = BaseConstructionCost;
	if (UnlockLevels.Count == 0 || !currency.IsValid)
	{
		return currency;
	}
	int num = gameStats.CashCount(base.BaseKey) + buildingWarehouseManager.GetCashBuildingCount(base.BaseKey);
	int val = gameStats.NumberOf(base.BaseKey) + buildingWarehouseManager.GetBuildingCount(base.BaseKey) - num;
	if (!currency.IsMatchingName("Gold"))
	{
		int num2 = UnlockLevels.Count((int l) => l <= gameState.Level);
		if (num >= num2)
		{
			currency = new Currency("Gold", GoldCostAtMax);
		}
	}
	if (currency.IsMatchingName("Gold"))
	{
		decimal amount = 2m * (decimal)Math.Max(0, val);
		currency += amount;
	}
	return currency;
}
