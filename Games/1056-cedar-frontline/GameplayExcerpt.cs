// Cedar Frontline · 雪松前线 · PlayerAutoshoot.IsAutoShootNeeded
// 自动射击开关打开且存在命中对象时，只有仍存活的敌人或僵尸会通过检查。
private bool IsAutoShootNeeded()
{
  if (!isEnabled) return false;
  if (!player) return false;
  if (!player.FireHitObject) return false;

  var enemy = player.FireHitObject.GetComponentInParent<EnemyBehaviour>();
  if (enemy && enemy.IsAlive())
  {
    return true;
  }

  var zombie = player.FireHitObject.GetComponentInParent<ZombieBehaviour>();
  if (zombie && zombie.IsAlive())
  {
    return true;
  }

  return false;
}
