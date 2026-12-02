// Survival.io · 忍者生存与局内技能 · WeaponsModule.SpawnBulletsCoroutine
// 协程分批从对象池取发射物，并订阅命中或寿命结束事件以回收。
private IEnumerator SpawnBulletsCoroutine(WeaponController weapon, float delay)
{
    var range = weapon.Model.Range;
    var bulletType = weapon.Model.BulletType;
    var controller = _bulletControllerMap[bulletType];
    var bulletIndex = weapon.Model.BulletIndex;
    var pool = _view.BulletsPool[bulletIndex];
    var unit = _levelManager.WeaponsMap[weapon];
    var count = weapon.Model.Count;

    for (int i = 0; i < count; i++)
    {
        var view = pool.Get<BulletView>();
        var moveSpeed = weapon.Model.BulletMoveSpeed;
        var lifeTime = weapon.Model.BulletLifeTime;
        var damage = weapon.Model.Damage;
        var orbitRadius = weapon.Model.OrbitRadius;

        var model = new BulletModel(bulletType, bulletIndex, i, count, moveSpeed, lifeTime, range, damage, orbitRadius, unit.TeamID);
        var bullet = (BulletController)Activator.CreateInstance(controller, new object[] { view, model, unit });
        _injector.Inject(bullet);

        var bulletPosition = unit.View.BulletNode.position;
        var aimPosition = GetAimPosition(unit, range, bulletType);
        bullet.Init(bulletPosition, aimPosition);

        bullet.ON_COLLIDE_ENEMY += RemoveBullet;
        bullet.ON_LIFETIME_END += RemoveBullet;

        _gameManager.Bullets.Add(bullet);

        yield return new WaitForSeconds(delay);
    }
}
