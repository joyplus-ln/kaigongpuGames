// 泡泡弹射合成 · Bubble Merge Study · LevelBehavior.GetPair
// 带特殊效果的气泡跳过，只有找到第一枚且允许补位时才尝试生成第二枚。
public BubblesPair GetPair(Branch branch, int stageIndex, bool spawnNew = false)
{
    BubbleBehavior firstBubbleBehavior = null;
    int firstBubbleIndex = -1;

    for(int i = 0; i < bubbles.Count - 1; i++)
    {
        if (bubbles[i].Data.branch == branch && bubbles[i].Data.stageId == stageIndex && bubbles[i].BubbleSpecialEffect == null)
        {
            firstBubbleBehavior = bubbles[i];
            firstBubbleIndex = i;

            break;
        }
    }

    if(firstBubbleBehavior == null)
        return null;

    BubbleBehavior secondBubbleBehavior = null;

    for (int i = firstBubbleIndex + 1; i < bubbles.Count; i++)
    {
        if (bubbles[i].Data.branch == branch && bubbles[i].Data.stageId == stageIndex && bubbles[i].BubbleSpecialEffect == null)
        {
            secondBubbleBehavior = bubbles[i];

            break;
        }
    }

    if(secondBubbleBehavior == null)
    {
        if (spawnNew)
        {
            BubbleSpawnData bubbleSpawnData = new BubbleSpawnData() { branch = branch, stageId = stageIndex };
            BubbleData newBubbleData;

            if (LevelController.CreateRandomBubbleData(bubbleSpawnData, out newBubbleData))
            {
                secondBubbleBehavior = SpawnBubble(newBubbleData, GetRandomPosition(), true, Vector2.zero);

                return new BubblesPair() { bubbleBehavior1 = firstBubbleBehavior, bubbleBehavior2 = secondBubbleBehavior };
            }
        }

        return null;
    }

    return new BubblesPair() { bubbleBehavior1 = firstBubbleBehavior, bubbleBehavior2 = secondBubbleBehavior };
}
