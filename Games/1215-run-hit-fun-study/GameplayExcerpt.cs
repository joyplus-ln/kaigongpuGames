// Switchtrail Lab · RunHitFun · PlayerRunState.OnTICK
// 攻击定时器触发即重置。此时没有目标或没有子弹就跳过攻击。
private void OnTICK()
{
    _player.View.transform.position = Vector3.Lerp(_player.View.transform.position, NewPlayerPosition(), Time.deltaTime * _playerChangeSideSpeed);

    if (Time.time > _attackTime)
    {
        _attackTime = float.MaxValue;

        _player.RunAnimationBulletVisibility(0);

        if (_player.Target == null || !HasBullets()) return;

        _gameManager.Model.BulletsCount--;
        _gameManager.Model.SetChanged();
        _gameManager.Model.Save();

        _player.FireAttack();
    }

    if (Time.time > _nextAttackTime && _isAttackProcess)
    {
        _isAttackProcess = false;
        _player.RunAnimationBulletVisibility(_gameManager.Model.BulletsCount);
    }
}
