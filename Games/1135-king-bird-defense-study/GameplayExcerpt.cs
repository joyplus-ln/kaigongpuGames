// King Bird Defense · 路线塔防 · EnemyWave.Update
// 本波敌人全部生成后归零计数并推进波次，仍有后续波时暂停等待玩家开始。
void Update ()
{

	if (runWave) {

		if (currentWave <= (waveList.Count - 1)) {

			if (_timerFirst >= waveList [currentWave].firstDelay && !waitNextWave) {
				_timerFirst = 0.0f;
				waitNextWave = true;

			} else if (!waitNextWave)
				_timerFirst += Time.deltaTime;


			if (waitNextWave) {
				_timerBetween += Time.deltaTime;
				if (_timerBetween >= waveList [currentWave].betweenDelay
				    && enemyInWaveCounter <= (waveList [currentWave].enemyInwave.Count - 1)) {
					_timerBetween = 0.0f;
					SpawnEnemy (waveList [currentWave].enemyInwave [enemyInWaveCounter], startPos);
					enemyInWaveCounter++;
					UIManager._instance.UpdateWave (currentWave + 1, waveList.Count);
				}
				if (enemyInWaveCounter == waveList [currentWave].enemyInwave.Count) {
					enemyInWaveCounter = 0;
					currentWave++;
					_timerFirst = 0.0f;
					waitNextWave = false;
					if (currentWave <= (waveList.Count - 1))
						GameManager._instance.StopWave ();
				}
			}



		} else
			GameManager._instance.CheckGameResult ();

	}

}
