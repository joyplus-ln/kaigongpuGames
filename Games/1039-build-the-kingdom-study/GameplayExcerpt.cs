// 小小帝国 · BuildTheKingdom · GoldGenBuildingEntity.TapBuilding
// 叛乱或战斗期间会阻止点击收益，暴击时将本次金币乘以 10。
public override void TapBuilding()
{
	if (InRevolution() || !IsCombatEncounterComplete() || !GetUIManager().AllowInterruption())
	{
		return;
	}
	double num = GetGoldPerTap(GetLevel(), countTempBonus: true);
	float num2 = Random.Range(0f, 100f);
	bool flag = false;
	if ((double)num2 < 1.0 + GetBonus(BonusID.BonusCriticalGold))
	{
		flag = true;
		num *= 10.0;
	}
	GetCurrencyManager().GetGold().AddCurrencyAmount(num);
	if (GetActiveBuilding().GetEntityID() == GetEntityID())
	{
		if (flag)
		{
			for (int i = 0; i < 10; i++)
			{
				GetVillager().FireCoin();
			}
		}
		else
		{
			GetVillager().FireCoin();
		}
		GetUIManager().ShowCoinDisplay(ConvertNumberToNiceNumber(num));
		if (animator != null)
		{
			animator.SetTrigger("Grow");
		}
		GetCurrencyManager().RegisterATap();
	}
	if (entityID == EntityID.BuildingCottage && GetLevel() == 0)
	{
		if (GetCurrencyManager().GetGold().GetCurrencyAmount() >= 50.0)
		{
			GetTutorialTextManager().ProgressTutorial(TutorialTextID.TapToEarnGold);
		}
		if (GetCurrencyManager().GetGold().GetCurrencyAmount() >= 100.0)
		{
			GetTutorialTextManager().StartTutorial(TutorialTextID.PressUpgrade);
		}
	}
}
