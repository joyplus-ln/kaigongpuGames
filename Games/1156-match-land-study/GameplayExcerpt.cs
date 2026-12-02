// 气泡英雄 · MatchLandPuzzleRPG · LevelManager.QueueAttacks
// 只有棋子得分表存在对应类型的英雄进入队列，连击动画结束后再按配置间隔出手。
private IEnumerator QueueAttacks()
{
	yield return null;
	if (Hero.HeroAnimationCounter != 0)
	{
		yield return null;
	}
	Hero[] attackHeroes = (from o in LevelManager.Heroes
	where BattleStatsProfile.TileScore.Keys.Contains(o.Data.TileType)
	select o).ToArray<Hero>();
	Hero.HeroAnimationCounter++;
	if (this.ComboCounter.ComboCount > 0)
	{
		yield return null;
		while (UI_ComboCounter.Animating)
		{
			yield return null;
		}
	}
	Dictionary<Hero, LevelManager.AttackData> AttackDataList = this.CalculateAttackData(attackHeroes);
	for (int i = 0; i < attackHeroes.Length; i++)
	{
		base.StartCoroutine(attackHeroes[i].Attack(AttackDataList[attackHeroes[i]]));
		yield return new WaitForSeconds(Tuning.AttackOverlapDelay);
	}
	yield return new WaitForSeconds(1f);
	Hero.HeroAnimationCounter--;
	yield break;
}
