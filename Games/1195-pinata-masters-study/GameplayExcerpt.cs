// Pinata Masters · 彩罐粉碎大师 · ShooterBody.TryFire
// 双发需要满足计数频率且至少有两发弹药，扣完最后一发时触发弹尽事件。
private void TryFire()
{
    if (!shooter.IsShadow && currentWeapon.IsReady && ammo > 0u)
    {
        SetFireAnimation();
        counterForDoubleShot = ammo == 1u ? counterForDoubleShot : counterForDoubleShot + 1;
        bool isDoubleShot = (counterForDoubleShot % Player.GetDoubleShotRate() == 0) && (ammo > 1u) && !shooter.IsShadow;
        currentWeapon.Fire(target, isDoubleShot);

        ammo = isDoubleShot ? ammo - 2u : ammo - 1u;
        UILevel.Prefab.Instance.Ammo(ammo);

        if (ammo == 0 && OnOutOfAmmo != null)
        {
            OnOutOfAmmo();
        }
        if (OnShotRelease != null)
        {
            OnShotRelease((int)ammo);
        }
    }
}
