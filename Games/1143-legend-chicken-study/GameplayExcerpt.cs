// Featherhold Workshop · 萌鸡传说 · EnemiesSpawner.SpawnEnemyByStage
// 达到子关战斗上限且未开启刷怪模式时进入首领分支，首领移除后敌人清空才触发过关。
public void SpawnEnemyByStage()
{
    if((StageController.Instance.FightNumber >= StageController.Instance.MaxAmountOfFightsPerSubStage) && !StageController.Instance.FarmMode)
    {
        if (_currentBossFightPreview != null)
            return;

        Boss selectedBoss = _availableBosses[Random.Range(0, _availableBosses.Count)];
        BossFightPreview bossFightPreview = Instantiate(_bossFightPreview);
        bossFightPreview.Initialize(selectedBoss.Parameters.BossRenderView, () => {

            Boss boss = Instantiate(selectedBoss);
            boss.Initialize(_spawnPoint.position, () =>
            {
                _currentEnemies.Remove(boss);

                if (_currentEnemies.Count <= 0)
                {
                    StageCleared?.Invoke();
                }
            }, difficultyRatio);

            boss.transform.position = new Vector3(_spawnPoint.position.x, Random.Range(SpawnRangeNum1, SpawnRangeNum2));
            _currentEnemies.Add(boss);

        });

        _currentBossFightPreview = bossFightPreview;
        return;
    }

    if (_spawnEnemiesCoroutine == null)
        _spawnEnemiesCoroutine = StartCoroutine(SpawnEnemies());
    else
    {
        StopCoroutine(_spawnEnemiesCoroutine);
        _spawnEnemiesCoroutine = StartCoroutine(SpawnEnemies());
    }

    _currentBossFightPreview = null;
}
