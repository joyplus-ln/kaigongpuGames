// Cloudspar Studio · 龙珠超级赛亚人 · Enemy.Attacks
// 近身连击计数达到两段后归零，玩家离开后尚在等待的技能可以取消。
private void Attacks()
{
	if (hm.IsDead)
	{
		return;
	}
	if (ed.CurrentAttack == 0 && IsDetectPlayer && ed.IsReadyAttack_J)
	{
		CancelUsedSkill();
		ed.IsReadyAttack_J = false;
		ed.CurrentAttack_J++;
		ed.StartAttacks(ed.CurrentAttack_J);
		if (ed.CurrentAttack_J >= 2)
		{
			ed.CurrentAttack_J = 0;
		}
	}
	else if (ed.CurrentAttack == 0 && !IsDetectPlayer && IsPlayer && !IsWaitUsedSkill && ed.Damages.Length > 2)
	{
		_WaitUsedSkill = StartCoroutine(WaitUsedSkill());
	}
	else if (!IsPlayer && IsWaitUsedSkill)
	{
		CancelUsedSkill();
	}
	if (!IsPlayer && IsAttackDefault && !IsWaitAttackDefault && ed.CurrentAttack == 0 && !IsWaitComeBack)
	{
		_WaitAtackDefault = StartCoroutine(WaitAtackDefault());
	}
	else if (IsPlayer && IsWaitAttackDefault && IsAttackDefault)
	{
		StopCoroutine(_WaitAtackDefault);
		eh.IsKnock = true;
		IsWaitAttackDefault = false;
	}
}
