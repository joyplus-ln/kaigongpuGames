// Meadow Grid · 猫咪数独 · Tile.HandleDoubleClick
// 已经判错或已经揭示的格子会提前退出，重复点击不会再次扣心。
private void HandleDoubleClick()
{
    if (isRedCrossActive || spawnedCow) return;

    if (isCow)
    {
        AudioManager.Instance.Play("Cow");
        EnableCow();
    }
    else
    {
        Vibration.Vibrate(50);

        AudioManager.Instance.Play("RedCross");

        isRedCrossActive = true;
        cross.GetComponent<SpriteRenderer>().color = Color.red;
        cross.SetActive(true);

        levelGenerator.LessHeart();
    }
}
