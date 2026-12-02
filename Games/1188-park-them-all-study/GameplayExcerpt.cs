// Park Them All · 车辆与乘客配色 · PlayerManager.CheckPlayerAvailable
// 上车后更新已占座数并推进队列，等调度完成且所有停车位都被占用时判定失败。
public IEnumerator CheckPlayerAvailable()
{
    changing++;
    for (int i = 0; i < Players_List.Count; i++)
    {
        List<PlayerColor> currentList = Players_List[i];

        if (currentList.Count == 0)
            continue;

        ColorEnum PlayerColor = currentList[0].Color;
        GameObject passanger = currentList[0].player;
        PlayerMovement playerMovement = passanger.GetComponent<PlayerMovement>();

        for (int j = 0; j < ParkingManager.instance.ParkedCar.Count; j++)
        {
            GameObject car = ParkingManager.instance.ParkedCar[j];
            CarMovement carMovement = car.GetComponent<CarMovement>();
            ColorEnum carColor = carMovement.CarColor;

            if (carMovement.FilledSeat < carMovement.NumberOfSeats && carColor == PlayerColor)
            {
                carMovement.FilledSeat++;
                carMovement.Players.Add(passanger);
                //  Debug.Log("Filled " + carMovement.FilledSeat + " " + carColor + " " + currentList[0].player.name);
                playerMovement.MovePlayer(car);

                if (currentList.Count > 1)
                {
                    currentList.RemoveAt(0);
                }
                else
                {
                    currentList.RemoveAt(0);  // Removing the last player in line
                                              //  Debug.Log("Queue empty after player moved.");
                }

                ChangeQueue(i);
                break;  // Exit loop once a player has moved
            }
        }

        yield return new WaitForSeconds(.15f);  // Small delay to ensure correct timing
    }
    yield return new WaitForSeconds(1f);
    changing--;
    if(ParkingManager.instance.MaximumParkingCount == ParkingManager.instance.ParkedCar.Count)
    {
        if (changing == 0)
        {
            GameManager.Instance.GameLost();
        }
    }

    yield return null;
}
