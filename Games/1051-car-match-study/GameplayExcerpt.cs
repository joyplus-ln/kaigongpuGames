// 汽车拥堵解密 · Car Match Study · SlotManager.CheckAndMergeCars
// 静止车辆才加入合并分组，一轮只取一个分组的三辆，槽位全占且无可合并组时判败。
public void CheckAndMergeCars()
{
    bool isMatching = false;

    if (allCarInSlots.Count == allSlots.Count)
    {
        var carGroup = allCarInSlots.GroupBy(car => car.carType);
        isMatching = carGroup.Any(group => group.Count() >= 3);
    }

    if (allCarInSlots.Count == allSlots.Count)
    {
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (!isMatching)
                EventManager.Broadcast(GameEvent.OnLose);
        });
    }

    Dictionary<ItemType, List<CarController>> carGroups = new Dictionary<ItemType, List<CarController>>();

    allCarInSlots = allCarInSlots.OrderBy(car => car.transform.position.x).ToList();
    foreach (var car in allCarInSlots)
    {
        if (car == null || car.isMoving) continue;
        if (!carGroups.ContainsKey(car.carType))
            carGroups[car.carType] = new List<CarController>();

        carGroups[car.carType].Add(car);
    }

    List<CarController> mergedCars = new List<CarController>();

    foreach (var group in carGroups)
    {
        if (group.Value.Count >= 3)
        {
            mergedCars.AddRange(group.Value.Take(3));
            StartCoroutine(MergeCars(mergedCars));
            break; // Only process one group of three
        }
    }

    foreach (var car in mergedCars)
    {
        if (car.carType == ItemType.Ambulance && manager.uiManager.isTimerOpen && manager.allCarControllers.Count(c => c.carType == ItemType.Ambulance) <= 3)
        {
            manager.uiManager.isTimerOpen = false;
            manager.uiManager.timerParent.transform.DOScale(Vector3.zero, 0.5f).OnComplete(() =>
            {
                Destroy(manager.uiManager.timerParent);
            });
        }

        car.isMatching = true;
        tempCars.Remove(car);
        allCarInSlots.Remove(car);
        car.ClearSlot();
    }

    // SortCars();
}
