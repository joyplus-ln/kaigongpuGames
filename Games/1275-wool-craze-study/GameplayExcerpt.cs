// Wool Craze · 毛线编织 · ScrewGameManager.GetNextBoxColor
// 仅剩不足三段的颜色不会入池，已有活跃盒的颜色还须剩余超过三段才能再次出现。
public MyColor? GetNextBoxColor()
{
    var totalByColor = new Dictionary<MyColor, int>();
    foreach (var kv in screwStates) totalByColor[kv.Key] = kv.Value;
    foreach (var fs in freeSpots)
    {
        if (!fs.IsFree)
        {
            if (!totalByColor.ContainsKey(fs.HoldingScrewColor)) totalByColor[fs.HoldingScrewColor] = 0;
            totalByColor[fs.HoldingScrewColor]++;
        }
    }
    foreach (var stored in freeSpotStorage.screwColorsInside)
    {
        if (!totalByColor.ContainsKey(stored)) totalByColor[stored] = 0;
        totalByColor[stored]++;
    }

    var candidates = new List<MyColor>();
    foreach (var kv in totalByColor) if (kv.Value >= 3) candidates.Add(kv.Key);
    if (candidates.Count == 0) return null;

    var active = new HashSet<MyColor>();
    foreach (var b in boxes) if (b.CurrentState == BoxState.ACTIVE) active.Add(b.BoxColor);

    // Only allow duplicates if there are more than 3 screws
    var availableColors = new List<MyColor>();
    foreach (var c in candidates)
    {
        if (!active.Contains(c))
        {
            availableColors.Add(c);
        }
        else if (totalByColor[c] > 3)
        {
            // Allow duplicate only if more than 3 screws exist
            availableColors.Add(c);
        }
    }

    // If no new colors available, return null (don't create duplicate boxes)
    if (availableColors.Count == 0) return null;

    return availableColors[Random.Range(0, availableColors.Count)];
}
