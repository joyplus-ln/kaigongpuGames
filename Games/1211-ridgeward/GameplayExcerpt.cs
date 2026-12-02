// Ridgeward · 山脊守卫 · CharacterAttackingPhase.StartAttackEndPhase
// 远程攻击延后结算。目标瞬移后，反击仍可以命中。
public virtual void StartAttackEndPhase()
{
	int damage = _character.GetDamage();
	_character.Play(_character.GetAttackAnimation());
	Action action = delegate
	{
		Monster monster = _character.CurrentAttackTarget as Monster;
		if (monster == null || !monster.HasTeleported() || _character.IsCounterAttacking())
		{
			int num = 0;
			if (!_character.IsFireballAttack())
			{
				num = _character.CurrentAttackTarget.TakeDamage(_character, _character.GetCurrentWeapon(), damage, _character.GetLastJumpPosition());
			}
			int num2 = (_character.GetComboDamageBonus() <= 1) ? ((num > 0) ? _character.CurrentAttackTarget.DamageToWeapon : 0) : 0;
			if (num2 > 0)
			{
				_character.WeaponTakingDamage(num2);
			}
		}
		_character.PlayAttackLandingAnimation(_character.OnAttackFinished);
		if (!_character.IsFireballAttack() || _character.WasGoingBackward())
		{
			if (_character.PendingTargets != null && _character.PendingTargets.Count == 0)
			{
				_character.SetMovingBackward();
			}
		}
		else
		{
			_character.SetMovingForward();
		}
		_character.ResetAttackAttemptCount();
	};
	float delay = (!_character.IsRangedWeapon()) ? 0f : 0.25f;
	MonoExtensions.Execute(delay, action);
	_character.MaybeThrowProjectiles(damage, _character.CurrentAttackTarget, _character.CurrentAttackTarget.GetPosition(), 0.2f);
}
