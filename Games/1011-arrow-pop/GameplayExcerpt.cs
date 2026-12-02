// Arrow Pop 箭头蹦蹦消 · LevelRepresentation.IsMovementAllowedSimple
// 越界或离开平台判定可移出，道具可拦停、阻挡或改写后续方向。
public (PathStatus, List<Vector2Int>) IsMovementAllowedSimple(Vector2Int position, Direction direction)
{
    List<Vector2Int> path = new List<Vector2Int>();

    Vector2Int size = Size;
    int width = size.x;
    int height = size.y;

    Vector2Int currentPosition = position;

    int steps = 0;
    while (steps < 100)
    {
        steps++;

        Vector2Int nextPoint = DirectionHelper.Step(currentPosition, direction);

        if (nextPoint.x < 0 || nextPoint.x >= width || nextPoint.y < 0 || nextPoint.y >= height || !PlatformsGrid.Has(nextPoint.x, nextPoint.y))
        {
            return (PathStatus.Allowed, path);
        }
        else
        {
            // If another tile
            if (TilesGrid.Has(nextPoint.x, nextPoint.y))
                break;

            // If interactable
            if (InteractablesGrid.TryGet(nextPoint.x, nextPoint.y, out InteractableObjectBehavior interactable))
            {
                if (!interactable.TileCanGoThrough(null))
                    break;

                if (interactable.ShouldStopMovementHere(null))
                {
                    path.Add(nextPoint);

                    return (PathStatus.Stopped, path);
                }

                direction = interactable.GetOverridedDirection(direction);
            }
        }

        path.Add(nextPoint);

        currentPosition = nextPoint;
    }

    return (PathStatus.Blocked, path);
}
