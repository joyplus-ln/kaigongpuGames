// Monster Survivors · 走位、经验和武器成长 · EnemiesSpawner.Spawn
// 先试视野外或玩家周边，连续失败再往玩家方向内移，仍无有效位置就选场地边缘。
public void Spawn(EnemyType type, WaveOverride waveOverride, bool circularSpawn = false, int amount = 1, UnityAction<EnemyBehavior> onEnemyDiedCallback = null)
{
    for(int i = 0; i < amount; i++)
    {
        if (enemies.Count >= enemiesCap) return;

        var enemy = enemyPools[type].GetEntity();

        enemy.SetData(database.GetEnemyData(type));
        enemy.SetWaveOverride(waveOverride);

        var triesCount = 0;
        var maxTriesCount = 10;

        Vector3 position = Vector3.zero;
        bool foundPosition = false;

        while(triesCount < maxTriesCount)
        {
            triesCount++;

            if (circularSpawn)
            {
                float height = Camera.main.orthographicSize;
                float width = height * Camera.main.aspect;
                float diagonal = Mathf.Sqrt(width * width + height * height);
                position = PlayerBehavior.Player.transform.position + Random.onUnitSphere.SetZ(0).normalized * diagonal * 1.05f;
            } else
            {
                position = CameraManager.GetRandomPointOutsideCamera(0.5f);
            }

            if(StageController.FieldManager.ValidatePosition(position, Vector2.zero))
            {
                foundPosition = true;
                break;
            }
        }

        if (!foundPosition)
        {
            for (int j = 1; j < 10; j++)
            {
                var middlePosition = Vector3.Lerp(position, PlayerBehavior.Player.transform.position, 1 - j / 10f);

                if (StageController.FieldManager.ValidatePosition(middlePosition, Vector2.zero))
                {
                    foundPosition = true;
                    position = middlePosition;
                    break;
                }
            }
        }

        if (!foundPosition)
        {
            position = StageController.FieldManager.GetRandomPositionOnBorder();
        }

        enemy.transform.position = position;

        enemy.onEnemyDied += OnEnemyDied;
        if (onEnemyDiedCallback != null) enemy.onEnemyDied += onEnemyDiedCallback;

        enemy.Play();

        enemies.Add(enemy);
    }
}
