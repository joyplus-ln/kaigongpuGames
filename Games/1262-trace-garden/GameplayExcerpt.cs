// Trace Garden · 一笔花径 · OneLineBlock.OnMouseEnter
// 只有紧邻当前末点的空白非墙格能延长路径，回到末点的直接前驱才能撤销。
void OnMouseEnter ()
{
	if (GameManager.gameState != GameState.PLAYING) {
		return;
	}
	if (OneLineGameplayControl.instance.isDraging) {
		if (isFiled == false && isWall == false) {
			// fill block
			// chỉ tính là fill nếu block này ở cạnh block đã fill trước đó
			if (Vector3.Distance (transform.position, OneLineGameplayControl.instance.currentBlock.transform.position) <= 1) {
				OneLineGameplayControl.instance.currentBlock.nextBlock = this;
				OneLineGameplayControl.instance.currentBlock = this;

				isFiled = true;

				AudioManager.instance.PlaySound (AudioClipType.PlacePipe);
				if (OneLineGameplayControl.instance.isLevelEditor) {
					OneLineGameplayControl.instance.levelEditListBlockID.Add (id);
				} else {
					// kiểm tra thắng ngay sau khi fill
					OneLineGameplayControl.instance.CheckWin ();
				}
			}

		} else {
			// unfill block nếu user đi vòng lại 
			if (nextBlock == OneLineGameplayControl.instance.currentBlock) {
				OneLineGameplayControl.instance.currentBlock.isFiled = false;
				if (OneLineGameplayControl.instance.isLevelEditor) {
					OneLineGameplayControl.instance.levelEditListBlockID.Remove (nextBlock.id);
				}
				nextBlock = null;
				OneLineGameplayControl.instance.currentBlock = this;
				AudioManager.instance.PlaySound (AudioClipType.PlacePipe);

			}
		}
	}
}
