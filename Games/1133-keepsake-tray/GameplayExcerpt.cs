// Keepsake Tray · MatchingPad.CheckAndMarkIfThreeMatched
// 新物件至少位于第三格，向前两格若都是同类就一起改为已匹配并返回三件对象。
private bool CheckAndMarkIfThreeMatched(int lastIndex, MatchingType type, out MatchedThree matchedFlyers)
{
    matchedFlyers = null;

    // if inserted object is in the first or the second slot, match is impossible
    // also drop the check if the index is out of bounds for some reason
    // or the cell is empty
    if (lastIndex < 2 || lastIndex >= cells.Length || type == MatchingType.EMPTY)
    {
        return false;
    }

    bool matchedThree = type == cells[lastIndex - 1]?.type && type == cells[lastIndex - 2]?.type;
    if (matchedThree)
    {
        cells[lastIndex - 2].type = MatchingType.MATCHED;
        cells[lastIndex - 1].type = MatchingType.MATCHED;
        cells[lastIndex].type = MatchingType.MATCHED;
        matchedFlyers = new MatchedThree(cells[lastIndex - 2].flyer, cells[lastIndex - 1].flyer, cells[lastIndex].flyer);
    }
    return matchedThree;
}
