// Rivet Circuit · 铆钉战车 · EnemyManager.AlterDestroyEnemy
// 注销敌人后，只有 ID 与当前记录一致才计入清波进度。
public void AlterDestroyEnemy (IEnemy value)
{
    UnRegister (value);

    if (value.GetEnemyId () != current_enemy_id)
        return;

    current_number_enemy_destroyed++;

    if (current_number_enemy_destroyed >= total_enemy_in_the_wave)
    {
        current_wave_level++;
        current_wave_index = 1;

        if (GameData.Instance.WaveEnemyDataGroup.IsLastedLevel (current_wave_level))
        {
            current_wave_level = 1;

            PlayerData.LevelRound++;
            PlayerData.SaveLevelRound ();
            PlayerData.SaveHighLevelRound ();

            GameManager.Instance.EnableNextGame ();
        }

        RefreshData ();
        RefreshLevelRound ();
    }
}
