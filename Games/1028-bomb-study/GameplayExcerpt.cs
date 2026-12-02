// 泡泡大作战 · Bomb Arena Study · GameController.CheckBurn
// 空格可延续爆风，带炸弹的格触发连锁，可破坏格在清除时可能露出出口或道具。
private bool CheckBurn(BlockScript block, int direct, bool isFinal)
{
	if (block.Id == this.FreeId)
	{
		if (block.IsBom)
		{
			block.Bom.ImmediatelyBurn();
			block.IsBurnEffect = true;
			return false;
		}
		if (!block.IsBurnEffect)
		{
			if (isFinal)
			{
				GameObject gameObject = this.BurnFinal.Spawn(block.transform.position);
				gameObject.GetComponent<BurnEffect>().SetCell(block.Row, block.Coll);
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, (float)direct);
			}
			else
			{
				GameObject gameObject2 = this.BurnConnect.Spawn(block.transform.position);
				gameObject2.GetComponent<BurnEffect>().SetCell(block.Row, block.Coll);
				gameObject2.transform.localEulerAngles = new Vector3(0f, 0f, (float)direct);
			}
			block.IsBurnEffect = true;
			return true;
		}
		return false;
	}
	else
	{
		if (block.Id == this.BreakId)
		{
			block.GetComponent<SpriteRenderer>().enabled = true;
			this.CongDiem(5, block.transform.position);
			if (!block.IsBurnEffect)
			{
				if (block.IdGift >= 0)
				{
					if (block.IdGift == 100)
					{
						this.Finish.gameObject.SetActive(true);
						this.Finish.position = block.transform.position;
					}
					else
					{
						block.Gift.ActiveCanRemove();
					}
				}
				this.BurnPrefab.Spawn(block.transform.position).GetComponent<BurnEffect>().SetCell(block.Row, block.Coll);
				block.SetState(this.FreeId);
				block.IsBurnEffect = true;
			}
			return false;
		}
		return false;
	}
}
