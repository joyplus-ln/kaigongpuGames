// Orchard Stack · 水果排序 · SlotManager.CRTryClearMatch3
// 三个连续槽位必须都非空且食物类型相同，一次调用只清理第一组。
public IEnumerator CRTryClearMatch3()
{
    for (int i = 0; i < slots.Length - 2; i++)
    {
        if (!slots[i].IsEmpty &&
            !slots[i + 1].IsEmpty &&
            !slots[i + 2].IsEmpty &&
            slots[i].CurrentFood.FoodType == slots[i + 1].CurrentFood.FoodType &&
            slots[i + 1].CurrentFood.FoodType == slots[i + 2].CurrentFood.FoodType)
        {
            FoodType matchedType = slots[i].CurrentFood.FoodType;

            // Get the customer position who needs this food type
            CustomerManager customerManager = IngameManager.Instance.CustomerManager;
            Vector3 customerPos = customerManager.GetCustomerPositionForFood(matchedType);

            yield return StartCoroutine(CRClearFrom(i, customerPos));
            yield break;
        }
    }
}
