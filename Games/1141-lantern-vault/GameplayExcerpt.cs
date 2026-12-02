// Lantern Vault（灯影地牢） · Enemy.TakenDamage
// 生命降到零以下或恰好为零时才进入击败分支，血迹有独立的随机生成概率。
public void TakenDamage(int _amount)
{
    isAttack = true;
    StartCoroutine(IsAttackCo());
    hp -= _amount;

    if (hp <= 0)
    {
        float dropChance = 0.1f;
        float randomValue = Random.value;
        if (randomValue <= dropChance)
        {
            Instantiate(bloodPrefab, transform.position, Quaternion.identity);
        }
        EnemyPool.instance.Remove(this.gameObject);
        UIManager.instance.score++;
        UIManager.instance.UpdateScore();

        UIManager.instance.coinText.AddCoin(gold);
    }
}
