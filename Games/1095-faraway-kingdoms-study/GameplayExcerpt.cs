// 遥远的王国 · Faraway Kingdoms · GameplayManager.DropTreasures
// 随机落点最多试一百次，始终找不到可达位置时仍以战斗中心为落点。
public void DropTreasures(Vector3 centerPosition, int amount = 0)
{
	var count = 1;
	/*if (amount == 0)
		amount = Random.Range(_minMaxDropAmount.x, _minMaxDropAmount.y);*/

	var rotation = Quaternion.Euler(0f, 180f, 0f);
	var amountPerChest = Mathf.RoundToInt(amount / (float)count);
	var restAmount = amount;
	for (int i = 0; i < count; i++)
	{
		var position = centerPosition;
		var tries = 0;
		while (tries < 100)
		{
			var randomDir = Random.insideUnitSphere;
			randomDir.y = 0;
			randomDir.Normalize();

			var newPosition = centerPosition +
			                  randomDir * Random.Range(_rewardRandomRange.x, _rewardRandomRange.y);
			if (IsPositionReachableByPlayer(newPosition))
			{
				position = newPosition;
				break;
			}

			tries++;
		}

		var pos = position;
		var drop = Instantiate(_dropPrefab, centerPosition, rotation);
		var currentAmount = i == count - 1 ? restAmount : amountPerChest;
		drop.Drop(currentAmount, centerPosition, pos);
		restAmount -= amountPerChest;
	}
}
