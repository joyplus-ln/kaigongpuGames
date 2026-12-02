// Stick Guys Defense · 城堡防守 · WarriorAttack_1.attackDelay
// 首领受击后如果没有攻击目标，会把发起本次攻击的单位设为目标。
IEnumerator attackDelay()
{

    if (_shoot)
    {
        yield return new WaitForSeconds(.5f);
        _particles.Play();
    }

    else
    {
        yield return new WaitForSeconds(.3f);
        _particles.Play();
    }

    if (_target != null)
        _target.TakeDamage(_attack, 0);

    if (_targetBoss != null)
    {
        _targetBoss.TakeDamage(_attack, 0);

        if (_targetBoss.AttackTarget == null)
            _targetBoss.AttackTarget = this;
    }

    if (!isdead)
    {
        _boxCollider.enabled = true;
        _capsuleCollider.enabled = true;
    }


}
