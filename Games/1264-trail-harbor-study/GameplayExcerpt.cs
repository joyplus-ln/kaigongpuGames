// Trail Harbor · 蚂蚁搬运 · WormController.FindBestTarget
// 有同色目标还要能从外环走到它的接近格，找不到路径的候选会被跳过。
private CubeController FindBestTarget(CubeManager cubeManager, Color32 color)
{
    List<CubeController> candidates = cubeManager.FindExposedCubes(color);
    if (candidates.Count == 0) return null;

    Vector3 ringEntry = WormPathFinder.GetNearestRingPosition(transform.position, cubeManager);
    Vector2Int ringCoord = cubeManager.WorldToGrid(ringEntry);

    CubeController best = null;
    int bestSteps = int.MaxValue;

    foreach (CubeController cube in candidates)
    {
        if (!cubeManager.TryGetApproachCoord(cube.GridCoord, out Vector2Int approachCoord))
            continue;

        List<Vector2Int> path = WormPathFinder.FindPath(ringCoord, approachCoord, cubeManager);
        if (path == null) continue;

        if (path.Count < bestSteps)
        {
            bestSteps = path.Count;
            best = cube;
        }
    }

    return best;
}
