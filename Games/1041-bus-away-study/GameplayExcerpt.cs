// Bus Escape · 排队上车 BusAway · Vehicle.MoveToSlot
// 沿入口和停车点插值移动，到站后才登记车辆、关闭碰撞并按匹配状态发送到站事件。
public void MoveToSlot()
{
    // slot.isOccupied = true;
    Vector3[] waypoints = new Vector3[]
    {
        new(slot.enterPoint.position.x, transform.position.y, slot.enterPoint.position.z),
        new(slot.stopPoint.position.x, transform.position.y + 0.5f, slot.stopPoint.position.z),
    };
    ChangeScale(true);
    transform.DOPath(waypoints, .5f, PathType.CatmullRom).OnWaypointChange(waypointindex =>
        {
            if (waypointindex == 1)
            {
                transform.DORotateQuaternion(slot.stopPoint.rotation, 0.2f);
            }
        })
        .OnComplete(() =>
        {
            isMovingStraight = false;
            ParkingManager.instance.parkedVehicles.Add(this);
            //slot.isOccupied = true;
            transform.parent = slot.transform;
            GetComponent<BoxCollider>().enabled = false;
            //PlayerManager.instance.CheckPlayersOfsameColor(veh);
            // PlayerManager.instance.CheckColor(0);
            Debug.Log("Moved to slot");
            if (!PlayerManager.instance.isColormatched)
                EventManager.OnNewVehArrived?.Invoke();
            GetComponent<AudioSource>().enabled = false;
        });
}
