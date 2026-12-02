// Slice Chef: Food Survivor · 飞刀厨神 · EnemyManager.OnEnemyDeath
// 掉落模式按敌人的宝石配置分摊经验，每次分配受剩余经验限制。
public void OnEnemyDeath(SimpleEnemyController enemy)
{
	if (_currentEnemies.Contains(enemy))
		_currentEnemies.Remove(enemy);

	var exp = enemy.ExperienceForKill;
	var expCount = enemy.GemsToDrop.Count;
	if (_enableExpDropping)
	{
		var restExpo = exp;
		var expPerCount = Mathf.CeilToInt(exp / (float)expCount);
		var expToGem = expPerCount;
		for (int i = 0; i < expCount; i++)
		{
			if (expToGem > 0 && restExpo < expToGem)
			{
				expToGem = restExpo;
			}

			var prefab = GetExpGemPrefab(enemy.GemsToDrop[i]);
			DropExperience(prefab, enemy.transform.position, expToGem);
			restExpo -= expPerCount;
			if (restExpo == 0)
				expToGem = 0;
		}
	}
	else
	{
		OnExpCollected(exp);
	}

	if (NeedDropHeal())
		DropHeal(enemy.transform.position);


	if (GameplayManager.Instance.GameTimer - _lastCollectAllGemsDropTime > _collectAllGemsDropTime)
	{
		DropCollectAllGems(enemy.transform.position);
	}

	Destroy(enemy.gameObject);
	_defeatedEnemiesCount++;
}
