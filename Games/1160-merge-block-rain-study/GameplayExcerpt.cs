// Merge Block Rain · 数字拖拽合成 · NewvMergesItemControllers.MergeNumber
// 新值不大于零时直接调用后续回调，保留的正值则等数字动画结束后再推进下一步。
public void MergeNumber(int _number, Action _action = null)
{
	this.Number += _number;
	if (Singletion<NewGamesManagers>.Instance.curMaxNumber < this.Number)
	{
		Singletion<NewGamesManagers>.Instance.curMaxNumber = this.Number;
		Singleton<NewGamesPlayersPrefsManagers>.Instance.SaveData("GameMaxNumber", Singletion<NewGamesManagers>.Instance.curMaxNumber);
		this.DetectionNewNumber();
	}
	if (this.Number <= 0)
	{
		if (_action != null)
		{
			_action();
		}
		return;
	}
	this.RunAnimation("Narrow", delegate
	{
		this.image.sprite = NewDsUIsManagers.Instance.BaseNameAndTypeGetSprite("NumberIcon", string.Format("Num_{0}", this.Number.ToString("00")));
		this.highLight.sprite = NewDsUIsManagers.Instance.BaseNameAndTypeGetSprite("NumberIcon", string.Format("NumHighlight_{0}", this.Number.ToString("00")));
		NewvMergesEffectControllers NewvMergesEffectControllers = Singletion<NewGamesEntitysManagers>.Instance.CreateMergeEffect(this.effectFrame, this.Number, this.transform.position);
		NewvMergesEffectControllers.RunAnimation("Eliminate", null);
		this.RunAnimation("Expand", delegate
		{
			if (_action != null)
			{
				_action();
			}
		});
	});
}
