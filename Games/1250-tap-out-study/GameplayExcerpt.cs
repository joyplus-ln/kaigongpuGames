// Tap Out · 六边形箭头解谜 · LevelRepresentation.IsMovementAllowed
// 平台忙时返回忙碌状态。其他方块或机关挡路时结束搜索，上限为一百步。
public (PathStatus, List<Vector2Int>, bool) IsMovementAllowed(LevelTileBehavior levelTileBehavior, Vector2Int position, Direction direction)
{
    List<Vector2Int> path = new List<Vector2Int>();

    Vector2Int size = Size;
    int width = size.x;
    int height = size.y;

    Vector2Int startPosition = position;
    Vector2Int currentPosition = startPosition;

    bool directionChanged = false;

    int steps = 0;
    while(steps < 100)
    {
        steps++;

        Vector2Int nextPoint = DirectionHelper.Step(currentPosition, direction);

        if (nextPoint.x < 0 || nextPoint.x >= width || nextPoint.y < 0 || nextPoint.y >= height || !PlatformsGrid.Has(nextPoint.x, nextPoint.y))
        {
            path.Add(nextPoint);

            return (PathStatus.Allowed, path, directionChanged);
        }
        else
        {
            PlatformBehavior platform = PlatformsGrid.Get(nextPoint.x, nextPoint.y);
            if(platform.IsBusy)
                return (PathStatus.Busy, path, directionChanged);

            if(nextPoint != startPosition)
            {
                // If another tile
                if (TilesGrid.TryGet(nextPoint.x, nextPoint.y, out LevelTileBehavior tile))
                {
                    if (!tile.TileCanGoThrough(levelTileBehavior))
                        break;
                }
            }

            // If interactable
            if (InteractablesGrid.TryGet(nextPoint.x, nextPoint.y, out InteractableObjectBehavior interactable))
            {
                if(!interactable.TileCanGoThrough(levelTileBehavior))
                    break;

                if (interactable.ShouldStopMovementHere(levelTileBehavior))
                {
                    path.Add(nextPoint);

                    return (PathStatus.Stopped, path, directionChanged);
                }

                Direction overridedDirection = interactable.GetOverridedDirection(direction);
                if(direction != overridedDirection)
                {
                    direction = overridedDirection;

                    directionChanged = true;
                }
            }
        }

        path.Add(nextPoint);

        currentPosition = nextPoint;
    }

    return (PathStatus.Blocked, path, directionChanged);
}
