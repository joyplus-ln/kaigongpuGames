// Carousel Cove · 行李箱排序 · SlotManager.MergeControl
// 有多个颜色达到三件时会优先尝试队首乘客的颜色，无法交付且槽位已满时广播失败。
public void MergeControl()
{
    Dictionary<BaggageType, int> baggageKey = new Dictionary<BaggageType, int>();

    foreach (Baggage baggage in allBaggage)
    {
        if (!baggageKey.ContainsKey(baggage.baggageType))
        {
            baggageKey.Add(baggage.baggageType, 0);
        }

        baggageKey[baggage.baggageType]++;
    }

    BaggageType totalBaggageType = BaggageType.None;
    int totalBaggage = 0;

    List<BaggageType> mergeBaggageTypeList = new List<BaggageType>();

    foreach (KeyValuePair<BaggageType, int> BaggageCount in baggageKey)
    {
        if (BaggageCount.Value >= 3)
        {
            mergeBaggageTypeList.Add(BaggageCount.Key);

            totalBaggage = BaggageCount.Value;
            totalBaggageType = BaggageCount.Key;
        }
    }

    // Debug.Log("Colors in the list that are 3 or greater: " + string.Join(", ", mergeBaggageTypeList));  
    // Debug.Log("The most frequent color in the list: " + totalBaggageType + ", count: " + totalBaggage);

    while (!AIManager.Instance.FrontAITypes().Contains(totalBaggageType) && mergeBaggageTypeList.Count > 1)
    {
        if (mergeBaggageTypeList.Contains(totalBaggageType))
        {
            mergeBaggageTypeList.Remove(totalBaggageType);

            totalBaggageType = mergeBaggageTypeList[0];
        }
    }

    if (totalBaggage >= 3)
    {
        List<Baggage> mergeObjs = new List<Baggage>();
        foreach (var mergeBaggage in allBaggage)
        {
            if (mergeBaggage.baggageType == totalBaggageType && mergeObjs.Count < 3)
            {
                mergeObjs.Add(mergeBaggage);
            }
        }

        if (AIManager.Instance.CanMerge(totalBaggageType))
        {
            Merge(mergeObjs);
        }
        else if (!CanAddBaggage())
        {
            EventManager.Broadcast(GameEvent.OnLose);
        }
    }
    else if (!CanAddBaggage())
    {
        EventManager.Broadcast(GameEvent.OnLose);
    }

}
