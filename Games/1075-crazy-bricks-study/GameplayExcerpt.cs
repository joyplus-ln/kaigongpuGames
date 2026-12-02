// 疯狂的砖块 · Brick Physics Workshop · EnemyBox.downOneLine
// 位置和棋盘占用表同步更新，落到两条高度阈值时分别记录危险和结束条件。
private void downOneLine()
{
	bool flag = false;
	bool flag2 = false;
	Vector3 vector = default(Vector3);
	for (int i = 0; i < 21; i++)
	{
		for (int j = 0; j < 11; j++)
		{
			GameObject gameObject = enemys[i][j];
			if (!(gameObject != null) || (i < endL && (gameObject.name.Contains("type_2_4") || gameObject.name.Contains("type_1_6"))))
			{
				continue;
			}
			if (!isEmpty(i - 1, j))
			{
				if (i == endL - 1)
				{
					gameObject.SetActive(value: false);
				}
				continue;
			}
			Vector2 aimPos = gameObject.GetComponent<EnemyArray>().GetAimPos();
			float y = aimPos.y;
			Vector3 localPosition = gameObject.transform.localPosition;
			vector = new Vector3(localPosition.x, y - 64f, 0f);
			gameObject.transform.localPosition = vector;
			gameObject.GetComponent<EnemyArray>().SetAimPos(vector);
			Vector3 localPosition2 = gameObject.transform.localPosition;
			if (localPosition2.y <= -384f)
			{
				flag2 = true;
			}
			Vector3 localPosition3 = gameObject.transform.localPosition;
			if (localPosition3.y <= -448f)
			{
				flag = true;
			}
			if (i != 0)
			{
				enemys[i - 1][j] = gameObject;
				enemys[i][j] = null;
			}
		}
	}
	if (flag)
	{
		gdk_game_manager.PlaySound(AudioID.fuhuo);
		gdk_game_manager.DispachEvent(EventID.GAME_OVER_DAOJU);
		return;
	}
	if (flag2)
	{
		gdk_game_manager.PlaySound(AudioID.danger);
		gdk_game_manager.DispachEvent(EventID.SHOW_PLAY_DANGER);
	}
	else
	{
		gdk_game_manager.DispachEvent(EventID.HIDE_PLAY_DANGER);
	}
	OnSkillEnd();
}
