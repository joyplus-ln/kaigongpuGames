// Kitty Hideout 喵喵躲猫猫 · BoxPartObject.DetectCatsWithSameColor
// 用圆形范围查询附近猫咪，颜色吻合且盒子尚有名额时扣减计数，已登记物件不会重复触发入洞。
private void DetectCatsWithSameColor()
{
    if (currentColorID < 0)
    {
        return; // No color ID assigned yet
    }

    // Use OverlapCircle to detect cats in range
    Collider2D[] detectedColliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius, catLayerMask);

    foreach (Collider2D detectedCollider in detectedColliders)
    {
        if (detectedCollider == null)
        {
            continue;
        }

        // Try to find CatView component
        CatView catView = detectedCollider.GetComponent<CatView>();
        if (catView == null)
        {
            catView = detectedCollider.GetComponentInParent<CatView>();
        }

        if (catView != null && catView.CurrentColorID == currentColorID)
        {
            if (cachedBoxObject != null && cachedBoxObject.CurrentCount > 0)
            {
                cachedBoxObject.DecrementCurrentCount(1);
                if (!processedCats.Contains(catView))
                {
                    processedCats.Add(catView);
                    OnCatDetected(catView);
                }
            }
        }
    }
}
