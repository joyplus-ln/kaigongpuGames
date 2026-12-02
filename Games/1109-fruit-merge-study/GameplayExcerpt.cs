// Fruit Cascade Study · 缤纷消水果 · GameController.TryEliminatePair
// 优先取触底水果配对，再尝试同类未触底水果，找不到对应物时改在未触底水果中按种类找一对。
public bool TryEliminatePair()
{
    if (!CanMergeOrEliminate()) return false;

    var candidates = activeBalls
        .Where(ball => ball != null
                       && !ball.IsMerging
                       && ball.FatherBlackHoleId <= 0)
        .ToList();

    var floorBall = candidates
        .Where(ball => ball.HasTouchedFloor)
        .OrderByDescending(ball => ball.transform.position.y)
        .FirstOrDefault();

    BallEntity first = floorBall;
    BallEntity second = null;
    if (first != null)
    {
        second = candidates
            .Where(ball => ball != first && ball.HasTouchedFloor && ball.BallIndex == first.BallIndex)
            .OrderByDescending(ball => ball.transform.position.y)
            .FirstOrDefault();

        if (second == null)
        {
            second = candidates
                .Where(ball => ball != first && !ball.HasTouchedFloor && ball.BallIndex == first.BallIndex)
                .OrderBy(ball => ball.transform.position.y)
                .FirstOrDefault();
        }
    }

    if (first == null || second == null)
    {
        var pair = candidates
            .Where(ball => !ball.HasTouchedFloor)
            .GroupBy(ball => ball.BallIndex)
            .SelectMany(group => group.Count() >= 2
                ? new[] { group.OrderBy(ball => ball.transform.position.y).Take(2).ToArray() }
                : Enumerable.Empty<BallEntity[]>())
            .FirstOrDefault();
        if (pair != null && pair.Length == 2)
        {
            first = pair[0];
            second = pair[1];
        }
    }

    if (first == null || second == null) return false;
    RemoveByProp(first, second);
    return true;
}
