// Zombie Slayer · 僵尸围城与自动射击 · EnemyModule.FindNearestTargetForPlayer
// 最近目标可以在射程外，此时保留目标标记并禁用攻击判定。
private void FindNearestTargetForPlayer()
{
    float minDistance = float.MaxValue;
    EnemyController result = null;

    var playerPosition = _gameManager.Player.View.Position;

    foreach (var enemy in _gameManager.Enemies.ToList())
    {
        var targetPosition = enemy.View.HeadPosition;
        var distance = Vector3.Distance(playerPosition, targetPosition);

        if (IsOnScreen(targetPosition) && distance < minDistance)
        {
            minDistance = distance;
            result = enemy;
        }
    }

    if (result == null)
    {
        if (_gameManager.Target != null)
        {
            TryToSetTarget(false);
            _gameManager.Target = result;
            _view.TargetMarker.Visibility(false);
        }
    }
    else
    {
        if (result != _gameManager.Target)
        {
            _gameManager.Target = result;
            _gameManager.Target.InRange = false;

            Vector3 targetPosition = _gameManager.Target.View.HeadPosition;
            targetPosition.y = 0f;

            _view.TargetMarker.Position = targetPosition;
            _view.TargetMarker.Visibility(true);
        }

        if (_gameManager.ActiveWeapon != null)
        {
            var distance = Vector3.Distance(playerPosition, _gameManager.Target.View.HeadPosition);
            bool inRange = distance < _gameManager.ActiveWeapon.MaxRange;

            TryToSetTarget(inRange);
        }
        else
        {
            TryToSetTarget(false);
        }
    }
}
