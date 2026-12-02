// Picture Puzzle · 滑块拼图 · LevelController.TryToCollectBlock
// 计算时将棋盘位置加上拼块的枢轴偏移，任何一片错位或暂不可收集都停止提交。
public static void TryToCollectBlock(LevelBlockBehavior levelBlockBehavior, MovementMatrix movementMatrix, SimpleCallback onCollected = null)
{
    if (levelBlockBehavior != null)
    {
        TargetImage targetImage = levelBlockBehavior.TargetImage;
        if (targetImage == null)
            return;

        TargetImage.ImagePart currentPart = levelBlockBehavior.ImagePart;

        LevelFigure figure = levelBlockBehavior.Figure;
        Vector2Int pivotOffset = figure.PivotPoint;

        Vector2Int currentPartOffset = currentPart.Offset;
        Vector2Int blockPosition = levelBlockBehavior.MatrixPosition + pivotOffset;

        List<TargetImage.ImagePart> parts = targetImage.ImageParts;
        foreach (TargetImage.ImagePart part in parts)
        {
            if (part == currentPart)
                continue;

            LevelBlockBehavior partBlock = part.BlockBehavior;

            LevelFigure partFigure = partBlock.Figure;

            Vector2Int partOffsetDiff = part.Offset - currentPartOffset;
            Vector2Int desiredPosition = blockPosition + partOffsetDiff;

            Vector2Int partPosition = partBlock.MatrixPosition + partFigure.PivotPoint;

            if (partPosition != desiredPosition)
                return;
        }

        foreach (TargetImage.ImagePart part in parts)
        {
            LevelBlockBehavior partBlock = part.BlockBehavior;

            if (!partBlock.CanBeCollected())
            {
                partBlock.PlayBounceAnimation();

                return;
            }
        }

        CollectImage(targetImage);

        onCollected?.Invoke();

        Haptic.Play(Haptic.HAPTIC_HARD);

        AudioController.PlaySound(AudioController.AudioClips.imageComplete);
    }
}
