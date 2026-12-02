// Foodie Match Workshop · 烧烤排序 150 关 · RequiredPackageMatcher.TryFindBestMatchIndex
// 只比较能接收该食材的订单，优先剩余需求最少的一盒，需求相同则保留先扫描到的盒子。
public bool TryFindBestMatchIndex(
    IReadOnlyList<RequiredPackageModel> packages,
    int foodTokenId,
    out int packageIndex)
{
    packageIndex = -1;

    if (packages == null || foodTokenId <= 0)
    {
        return false;
    }

    int bestRemainingAmount = int.MaxValue;

    for (int i = 0; i < packages.Count; i++)
    {
        RequiredPackageModel package = packages[i];

        if (package == null || !package.CanAccept(foodTokenId))
        {
            continue;
        }

        if (package.RemainingAmount >= bestRemainingAmount)
        {
            continue;
        }

        packageIndex = i;
        bestRemainingAmount = package.RemainingAmount;
    }

    return packageIndex >= 0;
}
