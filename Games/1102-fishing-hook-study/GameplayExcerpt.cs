// 3D 真实钓鱼 · Fishing Hook · FightingUI.CheckCastingPin
// 先检测距标记不足 1 单位的窗口并触发事件 10，未命中时才检查不足 4.4 单位的窗口并触发事件 11。
public void CheckCastingPin(float fBarValue, float fPinValue)
{
	if (fBarValue < fPinValue + 1f && fBarValue > fPinValue - 1f)
	{
		OnCallBackResult(10, null);
	}
	else if (fBarValue < fPinValue + 4.4f && fBarValue > fPinValue - 4.4f)
	{
		OnCallBackResult(11, null);
	}
}
