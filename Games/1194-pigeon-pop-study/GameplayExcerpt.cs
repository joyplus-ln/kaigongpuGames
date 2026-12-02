// 疯狂鸽子 · Pigeon Pop · Gameplay.Attack
// 检查种子时排除吃过、重生中和无法接近的对象，选取啄击范围内命中值最小的一枚。
private void Attack()
{
	Seed seed = null;
	float num = BaseSceneManager<Gameplay>.Instance.currentLevel.seedsWidth;
	if (currentLevel.GetInsect() != null && currentLevel.GetInsect().HowIsPointIn(BaseSceneManager<Hen>.Instance.transform.position) < 1f)
	{
		currentLevel.GetInsect().WasEaten();
		if (currentLevel.GetInsect().IsGood())
		{
			BaseSceneManager<Hen>.Instance.TakeWorn();
			currentLevel.WormEaten(3);
		}
		else
		{
			BaseSceneManager<Hen>.Instance.FailFly();
			Finish(isFailed: true);
		}
		return;
	}
	if (currentLevel.GetFruitType() == Level.FruitType.Rotator)
	{
		(currentLevel as Rotator).Pecked();
	}
	if (currentLevel.HullPresent())
	{
		if (currentLevel.HullPecked(BaseSceneManager<Hen>.Instance.transform.position))
		{
			BaseSceneManager<Hen>.Instance.Fail();
			Finish(isFailed: true);
		}
		else
		{
			BaseSceneManager<Hen>.Instance.Attack();
		}
		return;
	}
	foreach (Seed allSeed in currentLevel.GetAllSeeds())
	{
		if (allSeed.seedState != Seed.SeedState.Eaten && allSeed.seedState != Seed.SeedState.Respawn && currentLevel.IsSeedAccesible(allSeed))
		{
			float num2 = allSeed.HowIsPointIn(BaseSceneManager<Hen>.Instance.transform.position + BaseSceneManager<Hen>.Instance.correction);
			if (num2 < num)
			{
				seed = allSeed;
				num = num2;
			}
		}
	}
	if (seed != null)
	{
		SeedPecked(seed);
		return;
	}
	BaseSceneManager<Hen>.Instance.Attack();
	if (currentLevel.GetFruitType() != Level.FruitType.Watermelon && currentLevel.GetFruitType() != Level.FruitType.Pea && currentLevel.GetFruitType() != Level.FruitType.Pistachio && currentLevel.GetFruitType() != Level.FruitType.Almond && currentLevel.GetFruitType() != Level.FruitType.Hazelnut && currentLevel.GetFruitType() != Level.FruitType.Durian)
	{
		currentLevel.FailAttack();
		wood.Play();
		BaseSceneManager<Hen>.Instance.dust.Play();
	}
}
