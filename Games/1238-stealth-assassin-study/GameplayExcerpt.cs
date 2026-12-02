// Quietstep Studio · 隐形刺客杀手 · EnemyCheckAttackState.IsCanFire
// 先用两处目标节点做遮挡检测，再检查敌人武器当前能否开火。
public void IsCanFire()
{
    var target = _enemy.View.FieldOfView.Target;
    if (target == null)
        return;

    var end = target.TargetNode.position;
    var start = _enemy.View.TargetNode.position;
    var direction = end - start;
    var distance = Vector3.Distance(start, end);

    var isObstacle = Physics.Raycast(start, direction, distance);
    if (isObstacle)
        return;

    var isCanFire = _weapon.IsCanFire;
    if (!isCanFire)
        return;

    _enemy.Aim(target.transform);
}
