// The Catapult Shooter · 导弹弹射器 · ProjectileStone.Shoot
// 普通投石机使用朝向、距离和 AI 类型计算冲量，首领弹丸使用独立的向量计算方式。
public override void Shoot(float distance = 0f, bool isAdditional = false)
{
	base.Shoot();
	Invoke("EnablingCollider", 0.5f);
	pointEffectorUses = 5f;
	if (_singleCatapult != null || _pvpCatapult != null)
	{
		if (distance != 0f)
		{
			int aiType = -1;
			if (NewDataController.instance.GetGameMode() == GameMode.Single && _singleCatapult.playerSide == GameSides.AI)
			{
				aiType = _singleCatapult._ai.catapultType;
			}
			Vector2 shootVector = GameMath.GetShootVector(launchFrom, distance, isAdditional, aiType);
			_rigidbody.AddForce(shootVector, ForceMode2D.Impulse);
		}
	}
	else if (distance != 0f)
	{
		Vector2 bossShootVector = GameMath.GetBossShootVector(distance);
		_rigidbody.AddForce(bossShootVector, ForceMode2D.Impulse);
	}
	rotateAllowed = true;
}
