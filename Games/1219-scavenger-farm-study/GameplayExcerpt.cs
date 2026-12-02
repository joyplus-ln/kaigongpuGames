// Scavenger · 农场找物 · Item.OnMouseDown
// 使用场景物品的名称定位清单图标，移动会跟在清单定位之后执行。
private void OnMouseDown()
{
    AudioManager.Instance.Play("Click");

    Debug.Log("Down " + gameObject.name);

    SaveProgress();

    scrollToImage = FindObjectOfType<ScrollToImage>();

    scrollToImage.itemClickStopCollider.SetActive(true);

    scrollToImage.ScrollToTargetImage(gameObject.name);
    targetImage = scrollToImage.targetImage.transform;

    Invoke("Move", .03f);
}
