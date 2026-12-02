// Merge Squad 2048 · 小队合成与生存 · EnemySpawn.SpawnEnemy
// 速度倍率使用封顶后的通关等级，生命使用完整通关等级，伤害只使用局内进度倍率。
private void SpawnEnemy(GameObject enemy)
{
    float xPos;
    float yPos;
    float sign = Mathf.Sign(Random.Range(-1, 2));

    if (Random.Range(0, 100) > 50)
    {
        xPos = 0.5f + 0.6f * sign;
        yPos = Random.Range(0, 100) / 100f;
    }
    else
    {
        xPos = Random.Range(0, 100) / 100f;
        yPos = 0.5f + 0.6f * sign;
    }

    Vector3 direction = Camera.main.ViewportToWorldPoint(new Vector3(xPos, yPos, -10));

    Ray ray = new Ray(currentCamera.transform.position, currentCamera.transform.position - direction);

    if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _gameData.GroundLayer))
    {
        var enemyGO = Instantiate(enemy, hit.point, Quaternion.identity);
        var enemyComp = enemyGO.GetComponent<EnemyComponent>();

        var gameProgressMultiplier = 1 + _gameProgress.GetValueForTimeFinish() / 2; 

        var multiplier = Mathf.Pow(_gameData.baseSpeedMultiplier, _db.PassedLevels.Value) * gameProgressMultiplier;
        var speedLevel = Mathf.Min(_gameData.enemyMaxSpeedLevel, _db.PassedLevels.Value);
        var multiplierSpeed = Mathf.Pow(_gameData.baseSpeedMultiplier, speedLevel) * gameProgressMultiplier;

        enemyComp.SetSpeed(multiplierSpeed);
        enemyComp.SetHealth(multiplier);
        enemyComp.SetDamage(gameProgressMultiplier);

        currentAmount++;
    }
}
