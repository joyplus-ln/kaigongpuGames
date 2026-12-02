// Alloy Patrol · 机器人 · EnemyAI_RingShooter.ShootRingBullet
// 给八枚子弹逐枚增加 45° 水平朝向，并写入同一套速度、伤害和射程。
public void ShootRingBullet()
{
    for (int i = 0; i < 8; i++)
    {
        GameObject obj = Instantiate(m_BulletPrefab1);
        obj.transform.position = transform.position + new Vector3(0, 1, 0);
        obj.transform.forward = Quaternion.Euler(0, i * 45, 0) * Vector3.forward;
        ProjectileBase projectile = obj.GetComponent<ProjectileBase>();
        projectile.m_Creator = gameObject;
        projectile.m_Speed = 6;
        projectile.m_Damage = 1;
        projectile.m_Range = 50;
        Destroy(obj, 10);
    }
}
