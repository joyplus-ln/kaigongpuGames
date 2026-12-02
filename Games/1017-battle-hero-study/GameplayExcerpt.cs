// 英雄之战 · Arena Tactics Workshop · LevelEnemyManager.SpawnEnemyCo
// 波次和小组分别等待配置时长，全部派完后协程继续等待场上敌人清空。
IEnumerator SpawnEnemyCo()
{
    for (int i = 0; i < EnemyWaves.Length; i++)
    {
        yield return new WaitForSeconds(EnemyWaves[i].wait);

        for (int j = 0; j < EnemyWaves[i].enemySpawns.Length; j++)
        {
            var enemySpawn = EnemyWaves[i].enemySpawns[j];
            yield return new WaitForSeconds(enemySpawn.wait);
            for (int k = 0; k < enemySpawn.numberEnemy; k++)
            {
                GameObject _temp = Instantiate(enemySpawn.enemy, spawnPosition + Vector2.up * 0.1f, Quaternion.identity) as GameObject;
                _temp.SetActive(false);
                _temp.transform.parent = transform;

                yield return new WaitForSeconds(0.1f);
                _temp.SetActive(true);
                //_temp.transform.localPosition = Vector2.zero;
                listEnemySpawned.Add(_temp);

                currentSpawn++;
                MenuManager.Instance.UpdateEnemyWavePercent(currentSpawn, totalEnemy);

                yield return new WaitForSeconds(enemySpawn.rate);
            }
        }
    }

    //check all enemy killed
    while (isEnemyAlive()) { yield return new WaitForSeconds(0.1f); }

    //yield return new WaitForSeconds(1);
    //GameManager.Instance.Victory();
}
