// 熊猫指挥官 · Panda Defense Workshop · Enemy.FireBullet
// 取出的子弹必须处于可用状态才能启动，轮询索引到达末尾后会绕回开头。
void FireBullet()
{
	if(transform.position.y > mainCameraTransform.position.y - 22f)
	{
		if(bulletIndex == enemyBulletPool.childCount)
			bulletIndex = 0;

		EnemyBullet tempScript = enemyBulletPool.GetChild(bulletIndex).GetComponent<EnemyBullet>();
		tempScript.GetComponent<EnemyDamage>().damage = damage;
		if(tempScript.available)
		{
			tempScript.enemyPosition = transform.position;
			tempScript.initialized = true;
			SoundManager.Instance.Play_EnemyFire();
			//break;
		}
		bulletIndex++;
	}
}
