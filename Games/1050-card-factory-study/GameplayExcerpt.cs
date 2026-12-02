// Cardmill Studio · 卡片工厂排序 · CardBox.OnTriggerEnter
// 只有检测已开启、存在空位且颜色相同时才接收，收下一张卡便释放传送带起点的一份额度。
private void OnTriggerEnter(Collider other)
{
    if (!detectionActive)
        return;
    // If all slots are already used, do nothing
    if (currentIndex >= cardSlots.Count)
        return;

    Card card = other.GetComponent<Card>();
    if (card == null)
        return;

    if (card.cardColor != boxColor)
        return;
    // Note: We don't strictly enforce color matching here unless requested?
    // User said: "don't count it as ingamecard. because it used now."
    // We assume physics collision implies valid insertion (or game relies on physics).

    // Notify Spawner that a card of this color is USED
    FindFirstObjectByType<CardsSpawner>().RegisterCardUsed(card.cardColor);

    Destroy(card.GetComponent<BoxCollider>());
    // Move card to next available slot
    Transform targetSlot = cardSlots[currentIndex];
    card.MoveToPositionAndStopSpline(targetSlot);
    FindFirstObjectByType<StartBox>().ReleaseOne();

    currentIndex++;

    // If all slots are filled → destroy this CardBox
    if (currentIndex >= cardSlots.Count)
    {
        Invoke(nameof(SpawnNextBox), .5f);
    }
}
