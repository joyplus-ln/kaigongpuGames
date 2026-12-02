// 箭头迷宫消除 · Arrow Serpent Workshop · SnakeBodySegment.OnCollisionEnter2D
// 蛇身、回退中的蛇头和正在移动的对方都会跳过阻挡处理。
private void OnCollisionEnter2D(Collision2D collision)
{
    // Only HEAD can detect collision
    if (type != SegmentType.HEAD)
    {
        return;
    }

    // Check if parent snake exists and is moving
    if (parentSnake == null || !parentSnake.IsMoving())
    {
        return;
    }

    // Only check collision when moving forward (running)
    if (!parentSnake.IsMovingForward())
    {
        return;
    }

    // Check if collided object is a snake segment
    SnakeBodySegment otherSegment = collision.gameObject.GetComponent<SnakeBodySegment>();
    if (otherSegment == null)
    {
        return;
    }

    // Check if it's a different snake (not our own segment)
    SnakeManager otherSnake = otherSegment.GetParentSnake();
    if (otherSnake == null || otherSnake == parentSnake)
    {
        return;
    }

    // If otherSnake is moving (Run or Return), ignore collision
    if (otherSnake.IsMoving())
    {
        return;
    }

    // Collision detected with another snake while running!
    Debug.Log($"Snake {parentSnake.gameObject.name} collided with {otherSnake.gameObject.name}! Stopping and returning...");

    // Play collision effects
    if (collisionVfxPrefab != null)
    {
        collisionVfxPrefab.Play();
    }

    // Play collision sound
    // Play a random collision sound from snakeCollisionClip array
    if (SoundManager.Instance.snakeCollisionClip != null && SoundManager.Instance.snakeCollisionClip.Length > 0)
    {
        int randomIndex = UnityEngine.Random.Range(0, SoundManager.Instance.snakeCollisionClip.Length);
        SoundManager.Instance.PlaySFX(SoundManager.Instance.snakeCollisionClip[randomIndex]);
    }
    HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);

    // Decrease life and update UI
    if (GameManager.Instance != null && GameManager.Instance.uiManager != null && GameManager.Instance.uiManager.GameUI != null)
    {
        GameManager.Instance.uiManager.GameUI.DecreaseLife();
    }

    // Stop immediately and return to start position
    parentSnake.Stop();
    parentSnake.Return();
}
