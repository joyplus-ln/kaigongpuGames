// Foundry Line · 铸线战役 · MeleeAttack.Check4Hit
// 能受伤的普通对象会接收伤害，可反弹的弹体则反转速度并把敌人层加入碰撞掩码。
public void Check4Hit()
{


    var hits = Physics2D.CircleCastAll(MeleePoint.position, areaSize, Vector2.zero, 0, CollisionMask);

    if (hits == null)
        return;

    foreach (var hit in hits)
    {
        var damage = (ICanTakeDamage)hit.collider.gameObject.GetComponent(typeof(ICanTakeDamage));
        if (damage == null)
            continue;

        var isProjectile = (Projectile)hit.collider.gameObject.GetComponent(typeof(Projectile));

        if (isProjectile)
        {
            isProjectile.Speed *= -1;
            isProjectile.LayerCollision = isProjectile.LayerCollision | GameManager.Instance.enemyLayer;
        }
        else
            damage.TakeDamage(damageToGive + extraDamage, pushObject, gameObject, Vector2.zero);

        if (playEarthQuakeOnHit)
        {
            CameraShake.instance.DoShake(0.1f, 0.1f);
        }

        if (hitEffect)
            PoolingSystemHelper.GetNextObject(hitEffect, true).transform.position = hit.point;


        if (!multiDamage)
            break;
    }
}
