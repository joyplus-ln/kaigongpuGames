// Bus Buddies 上车搭个伴 · PlayerManager.AnyCarColorMatched
// 命中时启动上车协程并结束扫描，全无匹配时重新安排本局失败检查。
public void AnyCarColorMatched()
{
    var cars = ParkingManager.instance.parkedVehicles;
    if (cars.Count <= 0)
    {
        return;
    }

    foreach (var car in cars)
    {
        if (activePlayerList.Count > 0 && activePlayerList[0].color == car.vehicleColor && !car.isFull)
        {
            isColormatched = true;
            StartCoroutine(activePlayerList[0].MoveToTruck(car));
            return;
        }
    }

    isColormatched = false;
    if (_rout != null)
        StopCoroutine(_rout);
    _rout = StartCoroutine(GameManager.instance.CheckIfGameOver());
}
