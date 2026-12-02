// Bubble Runner · 气泡跑酷 · MaterialObstacle.OnHit
// 只有身体碰撞进入计算，先把世界位置换算为障碍的局部横坐标，再决定命中哪一格。
public override void OnHit(IPlayerCollider collider)
{
	var blobMuscle = collider as BlobMuscle;
	if(blobMuscle == null || blobMuscle.type != BlobType.Body)
	{
		return;
	}
	var x = transform.InverseTransformPoint(blobMuscle.transform.position).x;
	var size = blockMaterials[0].transform.localScale.x;
	var width = blockMaterials.Length * size;
	int index = Mathf.FloorToInt((x + width / 2f)  / width * blockMaterials.Length);
	index = Mathf.Clamp(index, 0, blockMaterials.Length - 1);
	if(index >= blockMaterials.Length || values[index] < 0)
	{
		if(boxCollider != null)
		{
			boxCollider.enabled = false;
		}
		return;
	}


	if(!hited)
	{
		hitSpeed = Gameplay.Instance.Speed;
		blockMaterials[index].gameObject.SetActive(false);
		var block = (values[index] >= 0 && values[index] < blockMaterials[index].transform.childCount) ? blockMaterials[index].transform.GetChild(values[index]) : null;
		var fx = block != null ? block.GetChild(0) : null;
		if(fx != null )
		{
			fx.transform.parent = transform;
			fx.gameObject.SetActive(true);
		}

		hited = true;

	}

	blobMuscle.Blob.Decrease(0.05f +  values[index] * 0.05f);
	SoundManager.Instance.PlaySFX("punch", 0.2f + values[index] * 0.25f);
}
