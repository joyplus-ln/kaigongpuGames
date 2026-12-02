// Pirates Defense · 海盗放置塔防 · DragHander.OnEndDrag
// 松手位置须命中可部署通路且金币充足，通过时将单位放到该通路的纵坐标并重新开始冷却。
public void OnEndDrag (PointerEventData eventData)
{
	ItemBeingDragged = null;

	GameManager.Instance.IsDragCharacter = false;

	Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

	RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

	//If something was hit, the RaycastHit2D.collider will not be null.
	if (hit.collider != null) 
	{
		if (hit.collider.gameObject.tag == "LightWay" && GameManager.Instance.CoinBuyPirates >= CoinsBuy) 
		{
			Vector3 SpawnPosition = new Vector3 (hit.point.x, hit.collider.gameObject.transform.position.y , 0f);

			GameObject CharacterClone = (GameObject)Instantiate (CharacterObj, SpawnPosition, transform.rotation);

			timer = 0f;
			currentCount = CountDown;

			GameManager.Instance.LightWayName = "";

			GameManager.Instance.CoinBuyPirates -= CoinsBuy;

			sliderCountDown.gameObject.SetActive (true);

			AudioManager.Instance.PlayPiratAudio ();

			if (PlayerPrefs.GetInt ("FirtsPlay") == 0) 
			{
				UIManager.Instance.HideAllToturial ();

				PlayerPrefs.SetInt ("FirtsPlay", 1);

				UIManager.Instance.SpawnEnemyCurrentLevel ();

			}
		} 
	}

	transform.position = startPosition;
}
