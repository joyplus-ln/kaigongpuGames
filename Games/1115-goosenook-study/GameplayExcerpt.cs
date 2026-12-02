// Goosenook Studio · 抓大鹅 · SlotsController.CheckMatch
// 相同类型维持连数，遇到新类型就从一重新计数，且新物件必须是触发连数到三的那件。
private static bool CheckMatch(MatchableObjectBehavior matchableObject)
{
    if (objectsInSlots.IsNullOrEmpty()) return false;

    int counter = 1;
    MatchableObject matchable = objectsInSlots[0].MatchableObject;

    for (int i = 1; i < objectsInSlots.Count; i++)
    {
        if (objectsInSlots[i].MatchableObject == matchable)
        {
            counter++;

            if (counter == 3 && matchableObject == objectsInSlots[i])
            {
                RemoveMatch(i - 2);
                return true;
            }
        }
        else
        {
            counter = 1;
            matchable = objectsInSlots[i].MatchableObject;
        }
    }

    return false;
}
