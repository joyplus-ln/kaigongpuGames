// 3D 陷阱大师 · Trap Master · ScoreManager.IncreaseScore
// 计分会限制在零到目标之间，达到目标后再收到计分事件也会直接返回。
public void IncreaseScore(int amount)
{
    if (score >= maxScore)
        return;

    score += amount;

    slider.value += amount;

    // Clamp the score to the maximum score
    score = Mathf.Clamp(score, 0, maxScore);

    // Update the score text
    UpdateScoreText();

    if (score >= maxScore)
    {
        FindObjectOfType<GameManager>().Win();
        FindObjectOfType<PlayerSpawner>().startSpawning = false;
    }
}
