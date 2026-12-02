// The Zombie Realm · 僵尸射击塔防 · HandOfWeapon.ReloadMagazine
// 有剩余弹药时，装填量取剩余弹药和弹匣容量中的较小值。
public void ReloadMagazine()
{

    int _totalAmmo = Soldier.Instance.WEAPON_MANAGER.CURRENT_GUN_DATA.DATA.iCurrentAmmo;
    _tempAmmonOnMagazine = Soldier.Instance.WEAPON_MANAGER.CURRENT_GUN_DATA.iAmmoInMagazine;

    // if (_tempAmmonOnMagazine == Soldier.Instance.WEAPON_MANAGER.CURRENT_GUN_DATA.iAmmoInMagazine) return;//full
    if (_totalAmmo > 0)
    {
        if (_totalAmmo >= Soldier.Instance.WEAPON_MANAGER.CURRENT_GUN_DATA.iAmmoInMagazine)
            iAmmoInMagazine = _tempAmmonOnMagazine;
        else
            iAmmoInMagazine = _totalAmmo;
    }

    MainCode_Gameplay.Instance.m_WeaponShell.ShowBar(GetFactorBullet());//show shell
    bLoadingMagazine = false;

    m_animator.SetBool("isShooting", true);
}
