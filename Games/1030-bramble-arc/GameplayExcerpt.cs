// 弓箭传说Cosin · HeroAttackControl.AutoAttackUpdate
// 移动时更新目标，停下且间隔到期才尝试出手，转向完成后收尾并记录时间。
private void AutoAttackUpdate()
{
	if (!GameLogic.Hold.BattleData.Challenge_AttackEnable() || m_EntityHero.GetIsDead())
	{
		return;
	}
	if (m_EntityHero.m_MoveCtrl.GetMoving())
	{
		MissTargetImage();
		ReSearchTarget();
		SetCurrentTarget();
	}
	else
	{
		if (!GetAttacking() && Updater.AliveTime - attackEndTime > attackinterval)
		{
			FindTarget();
			if (m_EntityHero.m_HatredTarget != null)
			{
				OnMoveStart(m_JoyData);
			}
			else
			{
				MissTargetImage();
			}
		}
		if (m_EntityHero.m_HatredTarget != null && RotateOver())
		{
			OnMoveEnd(m_JoyData);
			attackEndTime = Updater.AliveTime;
		}
		SetCurrentTarget();
		RotateUpdate(m_EntityHero.m_HatredTarget);
	}
	CheckCurrentTarget();
}
