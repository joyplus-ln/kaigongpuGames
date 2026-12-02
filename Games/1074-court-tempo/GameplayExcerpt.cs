// 超级 3D 篮球（basketball battle fr2k） · BumpController.CheckBallInterception
// 对手未持球时直接退出，本方玩家拦截成功后接管球的持有人并切到持球移动。
private bool CheckBallInterception(BumpData data, E_ActorType actorType)
{
	if (!data.target.isHaveBall)
	{
		return false;
	}
	if (actorType == E_ActorType.MyPlayer)
	{
		Ball.Instance.Catcher = actor;
		actor.MoveType = E_MoveType.Hold;
		StatusSteal();
	}
	return true;
}
