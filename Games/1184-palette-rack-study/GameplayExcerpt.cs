// Palette Rack · 色块叠放 · BlockColorController.FindAllMatchThreeGroups
// 每组三个才能消除，连续长度除以三后只保留能组成整组的部分。
public List<(int startIndex, int count)> FindAllMatchThreeGroups(BlockData blockData)
{
    List<(int startIndex, int count)> matchGroups = new List<(int startIndex, int count)>();

    if (blockData.BlockColorsIndex.Count < 3) return matchGroups;

    int currentColor = blockData.BlockColorsIndex[blockData.BlockColorsIndex.Count - 1];
    int matchCount = 1;
    int startIndex = blockData.BlockColorsIndex.Count - 1;

    for (int i = blockData.BlockColorsIndex.Count - 2; i >= 0; i--)
    {
        if (blockData.BlockColorsIndex[i] == currentColor)
        {
            matchCount++;
        }
        else
        {
            if (matchCount >= 3) // Found a valid match-three group
            {
                int effectiveCount = (matchCount / 3) * 3;
                matchGroups.Add((startIndex, effectiveCount));
            }
            currentColor = blockData.BlockColorsIndex[i];
            matchCount = 1;
            startIndex = i;
        }
    }

    // Check the last set of matches
    if (matchCount >= 3)
    {
        int effectiveCount = (matchCount / 3) * 3;
        matchGroups.Add((startIndex, effectiveCount));
    }

    return matchGroups;
}
