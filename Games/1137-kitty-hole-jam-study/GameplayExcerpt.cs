// 猫咪洞洞乐 · Kitty Hole Workshop · BoxObject.DecrementCurrentCount
// 清零时先标记正在销毁以拦截再次扣减，收缩动效结束后检查胜利条件并销毁。
public void DecrementCurrentCount(int amount = 1)
{
    if (isDestroying)
    {
        return;
    }

    currentCount = Mathf.Max(0, currentCount - amount);
    UpdateCountText();

    if (currentCount == 0)
    {
        isDestroying = true;

        // Optional scale effect before destroy
        transform.DOScale(Vector3.zero, destroyScaleDuration)
            .SetEase(Ease.InBack)
            .SetDelay(0.35f)
            .OnComplete(() =>
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.CheckWinCondition();
                Destroy(gameObject);
            });
    }
}
