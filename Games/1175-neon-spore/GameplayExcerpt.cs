// Virus Blast（游戏内标题 BIO BLAST） · Player.SetWeaponsSetShooting
// 默认模式提前结束，其他模式开启时仅在未标记开火时启动两把武器，关闭时逐把停火。
public void SetWeaponsSetShooting(bool isShoot)
{
	if (_hasDefault)
	{
		return;
	}
	if (isShoot)
	{
		if (!_isShootWeapon)
		{
			_isShootWeapon = true;
			for (int i = 0; i < 2; i++)
			{
				_weapons[i].SetShooting(isShooting: true);
			}
		}
	}
	else
	{
		for (int j = 0; j < 2; j++)
		{
			_weapons[j].SetShooting(isShooting: false);
		}
	}
}
