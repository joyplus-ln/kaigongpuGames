// Miregleam Workshop · 超级史莱姆吞噬 · ObjectsDetector.Eat
// 只有带父节点且小于玩家的物件能被吞下，单件物品提供的成长计数最多为六。
IEnumerator Eat(Collider other)
{
    playerColliderSize = GetComponent<Collider>().bounds;

    // Get the size of the collider
    Bounds otherColliderSize = other.bounds;

    float playerSize = playerColliderSize.size.magnitude;
    float itemSize = otherColliderSize.size.magnitude;

    // Compare the sizes
    if (playerSize > itemSize && other.transform.parent)
    {
        if (!gameManager.gameStarted)
        {
            Destroy(other.transform.parent.gameObject);
            yield break;
        }

        float count = itemSize * 100;

        if (count > 6)
            count = 6;

        itemsCount += count;
        UpdateHealthBar();
        SetEatItemsCountText();
        StartCoroutine(CheckScalePlayerSize());

        playerAnim.Play("Eat");

        if (!AudioManager.Instance.audioSource.isPlaying)
            AudioManager.Instance.Play("Eat");

        ItemsManager.Instance.collectedItemsName.Add(other.transform.parent.gameObject.name);
        Destroy(other.transform.parent.gameObject);
    }

    yield return null;
}
