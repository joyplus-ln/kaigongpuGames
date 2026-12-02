// Whiskerview Studio · 找到猫找茬 · ClickDetector.CatFound
// 尚未找齐的进度会写入本地记录，最后一只则直接走胜利流程。
void CatFound(GameObject cat)
{
    AudioManager.Instance.Play("Cat");
    Vibration.Vibrate(40);

    catDataManager.AddGameObjectName(cat.name);

    Instantiate(particlePrefab, cat.transform.position, Quaternion.identity);
    ChangeCatProperties(cat);
    catsCount++;
    SetCatsCountText();

    if (catsCount == allCatsCount)
    {
        FindFirstObjectByType<GameManager>().Win();
        return;
    }

    PlayerPrefs.SetInt("CatsCount", catsCount);
}
