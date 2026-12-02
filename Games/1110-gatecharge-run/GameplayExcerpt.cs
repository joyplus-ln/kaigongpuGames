// Gatecharge Run（闯门冲锋） · GunBehavior.Shoot
// 玩家和敌人的初始射向相反，第一发散布角缩为原来的十分之一，敌方弹丸禁用磁吸。
public void Shoot(float damage, bool isPlayerShooting)
{
    for (int i = 0; i < GunData.BulletsCount; i++)
    {
        BulletBehavior bullet = bulletPool.GetPooledComponent();

        bullet.transform.position = shootPointTransform.position;
        bullet.transform.rotation = Quaternion.identity;
        bullet.transform.localScale = Vector3.one;

        float bulletDamage = damage;

        Vector3 direction = isPlayerShooting ? Vector3.forward : Vector3.back;

        float spread = GunData.Spread;
        float halfSpread = GunData.Spread / 2f;

        if (!Mathf.Approximately(spread, 0))
        {
            float angle = Random.Range(-halfSpread, halfSpread);

            if(i == 0)
            {
                angle *= 0.1f;
            }

            Quaternion rotation = Quaternion.Euler(0, angle, 0);
            direction = rotation * direction;
        }

        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.forward, direction);

        bool applyMagnet = magnetBullets;

        // disable magnet for enemies
        if (!isPlayerShooting)
            applyMagnet = false;

        bullet.Init(this, bulletDamage, GunData.BulletSpeed, BulletRange, isPlayerShooting, applyMagnet);

        if (muzzleParticle != null) muzzleParticle.Play();
    }
}
