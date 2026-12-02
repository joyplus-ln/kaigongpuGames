// Match Joy · 3D 三件收集消除 · SlotsController.CheckMatch
// 只有扫描到第三件时正好遇到本次传入的物件，才从这组三连的第一格开始消除。
private static bool CheckMatch(MatchableObjectBehavior matchableObject)
{
    if (objectsInSlots.IsNullOrEmpty()) return false;

    int counter = 1;
    MatchableObject matchable = objectsInSlots[0].MatchableObject;

    for(int i = 1; i < objectsInSlots.Count; i++)
    {
        if(objectsInSlots[i].MatchableObject == matchable)
        {
            counter++;

            if(counter == 3 && matchableObject == objectsInSlots[i])
            {
                if (AudioController.IsVibrationEnabled())
                    Vibration.Vibrate(AudioController.Vibrations.shortVibration);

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
