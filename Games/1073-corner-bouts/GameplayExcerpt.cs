// Corner Bouts · 擂台回合 · CharacterBase.TakeDamage
// 站立角色越过拳击次数阈值后会被击倒并放下武器，玩家低于一半生命时所受伤害减半。
public void TakeDamage(float damage, DamageType damageType)
{
	if(damageType == DamageType.Punch)
	{
		punchCountSinceKnockout++;
		if(punchCountSinceKnockout > (isPlayer ? 4 : 3) && Standing)
		{
			if(Standing)
			{
				Behaviour.Unpin();
				KnockOut(Vector3.up * 5000);
			} else
			{
				//character.LaunchCharacter(Vector3.right * 10000);
			}

			if (weapon != null) Drop();
			punchCountSinceKnockout = 0;
			SoundManager.Instance.PlaySFX(SFXConst.PUNCH_HEAVY);
		} else
		{
			SoundManager.Instance.PlaySFX(SFXConst.PUNCH);
		}
	}


	if (isPlayer && healthBar.Value < 0.5f) damage = damage * 0.5f;
	hitCountSincePickUp++; 

	if (hitCountSincePickUp > 3)
	{
		hitCountSincePickUp = 0;

	}
	healthBar.Value -= damage;
	if (healthBar.Value <= 0) KnockOut(Vector3.up * 18000);
	if(healthBar.Value <= 0f && !Death)
	{
		Die();
	}
}
