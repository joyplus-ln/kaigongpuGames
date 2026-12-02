// Orbitwell Workshop · 超级黑洞吞噬 · CollectibleDestroy.OnTriggerEnter
// 先确认碰到的是有效收集物，再用它的武器名称选择要增加的弹药类型。
private void OnTriggerEnter(Collider other)
{
    if (other.TryGetComponent(out Collectible collectible)) {
        GameDataManager.instance.AddCoins(5);
        powerUpName = other.gameObject.GetComponent<Collectible>().WeaponName;
        powerUpManager.AddAmmo(powerUpName);
        ProgressBarCirlce(30);
        SoundManager.Instance.PlaySound(SoundManager.Instance.Collect);
        Destroy(other.gameObject);
    }
}
